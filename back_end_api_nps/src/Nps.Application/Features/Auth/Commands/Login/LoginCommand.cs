using MediatR;
using Nps.Application.Features.Auth.DTOs;

namespace Nps.Application.Features.Auth.Commands.Login
{
    public record LoginCommand(string Username, string Password) : IRequest<AuthResponseDto>;
    
}
