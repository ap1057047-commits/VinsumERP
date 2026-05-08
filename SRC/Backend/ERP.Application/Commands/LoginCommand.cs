using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
