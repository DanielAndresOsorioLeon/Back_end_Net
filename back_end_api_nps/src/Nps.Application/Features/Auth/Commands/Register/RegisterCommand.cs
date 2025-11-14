using MediatR;
using Nps.Application.Features.Auth.DTOs;

namespace Nps.Application.Features.Auth.Commands.Register
{
    public record RegisterCommand(string Username, string Password, string Role = "Votante") : IRequest<AuthResponseDto>;
}
