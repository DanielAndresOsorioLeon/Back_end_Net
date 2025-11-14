using Dapper;
using Microsoft.SqlServer.Server;
using Nps.Domain.Entities;
using Nps.Domain.Repositories;


namespace Nps.Infrastructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly DapperContext _context;

        public UserRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            var query = "SELECT * FROM Users WHERE Username = @Username";
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(query, new { Username = username });
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var query = "SELECT * FROM Users WHERE Id = @Id";
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<User>(query, new { Id = id });
        }

        public async Task AddAsync(User user)
        {
            var query = @"INSERT INTO Users (Username, PasswordHash, Role, IsLocked, FailedLoginAttempts)
                          VALUES (@Username, @PasswordHash, @Role, @IsLocked, @FailedLoginAttempts)";
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, user);
        }

        public async Task UpdateAsync(User user)
        {
            var query = @"UPDATE Users SET 
                          PasswordHash = @PasswordHash,
                          Role = @Role,
                          IsLocked = @IsLocked,
                          FailedLoginAttempts = @FailedLoginAttempts
                          WHERE Id = @Id";
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, user);
        }
    }
}
