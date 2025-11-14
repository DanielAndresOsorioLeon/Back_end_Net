using MediatR;
using Nps.Application.Common;
using Nps.Application.Contracts.Persistence;
using Nps.Application.Contracts.Services;
using Nps.Application.Features.Auth.DTOs;

namespace Nps.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public LoginCommandHandler(IUserRepository userRepository, IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);

            if (user == null)
                throw new UnauthorizedAccessException("Usuario no encontrado.");

            if (user.IsLocked)
                throw new UnauthorizedAccessException("La cuenta está bloqueada.");

            if (!PasswordHasher.Verify(request.Password, user.PasswordHash))
            {
                user.FailedLoginAttempts++;

                if (user.FailedLoginAttempts >= 3)
                {
                    user.IsLocked = true;
                }

                await _userRepository.UpdateAsync(user);
                throw new UnauthorizedAccessException("Credenciales incorrectas.");
            }

            // Reset de intentos fallidos
            user.FailedLoginAttempts = 0;
            await _userRepository.UpdateAsync(user);

            var token = _jwtService.GenerateToken(user);
            var refresh = _jwtService.GenerateRefreshToken();

            return new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Token = token,
                RefreshToken = refresh,
                ExpiresInMinutes = _jwtService.GetTokenExpiryMinutes()
            };
        }
    }
}
