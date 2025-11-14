using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Nps.Application.Common.Interfaces;
using Nps.Domain.Entities;
using Nps.Infrastructure.Persistence;
using System.Security.Cryptography;
using System.Text;



namespace Nps.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly DapperContext _context;
        private readonly IConfiguration _config;
        private readonly IJwtService _jwtService;
        private readonly string _connectionString;

        public AuthService(DapperContext dapper, IJwtService jwtService, IConfiguration config)
        {
            _context = dapper;
            _config = config;
            _jwtService = jwtService;
            //_connectionString = _config.GetConnectionString("DefaultConnection")!;
        }

        public async Task<(string AccessToken, RefreshToken RefreshToken)> LoginAsync(string username, string password)
        {
            using var connection = _context.CreateConnection();

            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM [User] WHERE Username = @Username",
                new { Username = username }
            );

            if (user == null)
                throw new Exception("Usuario no encontrado.");

            if (user.IsLocked)
                throw new Exception("La cuenta está bloqueada.");

            if (!VerifyPassword(password, user.PasswordHash))
            {
                // Contabilizar intentos fallidos
                user = await HandleFailedLoginAttempt(connection, user);
                throw new Exception("Contraseña incorrecta.");
            }

            // Restablecer intentos fallidos
            await ResetLoginAttempts(connection, user);

            // Generar tokens
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken(user);

            // Guardar refresh token en BD
            var query = @"INSERT INTO RefreshToken (UserId, Token, ExpiresAt, CreatedAt, IsRevoked)
                          VALUES (@UserId, @Token, @ExpiresAt, @CreatedAt, @IsRevoked)";

            await connection.ExecuteAsync(query, refreshToken);

            return (accessToken, refreshToken);
        }

        public async Task<User> RegisterAsync(string username, string password, string role = "Votante")
        {
            using var connection = new SqlConnection(_connectionString);

            var existing = await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM [User] WHERE Username = @Username",
                new { Username = username }
            );

            if (existing != null)
                throw new Exception("El usuario ya existe.");

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                Role = role
            };

            var query = @"INSERT INTO [User] (Username, PasswordHash, Role, IsLocked)
                          VALUES (@Username, @PasswordHash, @Role, @IsLocked);
                          SELECT CAST(SCOPE_IDENTITY() as int);";

            user.Id = await connection.ExecuteScalarAsync<int>(query, user);

            return user;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM [User] WHERE Username = @Username",
                new { Username = username }
            );

            return user != null && VerifyPassword(password, user.PasswordHash);
        }

        // ---------------- Helper methods ----------------

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }

        private async Task<User> HandleFailedLoginAttempt(SqlConnection connection, User user)
        {
            const string attemptsTable = "[FailedLogins]";
            const string userTable = "[User]";

            // Crear tabla si no existe
            await connection.ExecuteAsync($@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='{attemptsTable}' AND xtype='U')
                CREATE TABLE {attemptsTable} (
                    UserId INT PRIMARY KEY,
                    Attempts INT DEFAULT 0
                );");

            // Incrementar intento
            var attempts = await connection.ExecuteScalarAsync<int>($@"
                MERGE {attemptsTable} AS target
                USING (SELECT @UserId AS UserId) AS src
                ON target.UserId = src.UserId
                WHEN MATCHED THEN
                    UPDATE SET Attempts = Attempts + 1
                WHEN NOT MATCHED THEN
                    INSERT (UserId, Attempts) VALUES (@UserId, 1)
                OUTPUT inserted.Attempts;",
                new { UserId = user.Id });

            // Si supera 3 intentos, bloquear
            if (attempts >= 3)
            {
                await connection.ExecuteAsync($"UPDATE {userTable} SET IsLocked = 1 WHERE Id = @Id", new { Id = user.Id });
                user.IsLocked = true;
            }

            return user;
        }

        private async Task ResetLoginAttempts(SqlConnection connection, User user)
        {
            await connection.ExecuteAsync("DELETE FROM [FailedLogins] WHERE UserId = @UserId", new { UserId = user.Id });
        }
    }
}
