using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands;

public class UpdateProfileCommand : IRequest<ApiResponse<string>>
{
    public string UserCode { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
}