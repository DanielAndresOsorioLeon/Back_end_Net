using MediatR;
using Nps.Application.Common.Interfaces;
using Nps.Application.Features.Auth.DTOs;

namespace Nps.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
    {
        private readonly IAuthService _authService;

        public RegisterCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var user = await _authService.RegisterAsync(request.Username, request.Password, request.Role);
            var (accessToken, refreshToken) = await _authService.LoginAsync(request.Username, request.Password);

            return new AuthResponseDto
            {
                RefreshToken = refreshToken.Token,
                Username = user.Username,
                Role = user.Role
            };
        }
    }
}
