using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands;

public class StoredProcLoginCommand : IRequest<StoredProcLoginResponse>
{
    public string EmpCode { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
