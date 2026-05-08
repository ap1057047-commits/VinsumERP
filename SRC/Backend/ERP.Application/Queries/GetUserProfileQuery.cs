using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries;

public class GetUserProfileQuery : IRequest<ApiResponse<ProfileResponse>>
{
    public string UserCode { get; set; } = string.Empty;
}