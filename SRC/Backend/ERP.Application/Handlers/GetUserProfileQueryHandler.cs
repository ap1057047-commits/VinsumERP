using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers;

public class GetUserProfileQueryHandler : IRequestHandler<GetUserProfileQuery, ApiResponse<ProfileResponse>>
{
    private readonly ERPContext _context;

    public GetUserProfileQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<ProfileResponse>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrEmpty(request.UserCode))
            {
                return new ApiResponse<ProfileResponse>
                {
                    Success = false,
                    Message = "Missing userCode"
                };
            }

            var employee = await _context.EmployeeMasters
                .Where(e => e.UserCode == request.UserCode)
                .Select(e => new ProfileResponse
                {
                    EMPLID = e.Emplid,
                    UserName = e.UserName,
                    EmailID = e.EmailId,
                    MOBILE_NO = e.MobileNo
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (employee == null)
            {
                return new ApiResponse<ProfileResponse>
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            return new ApiResponse<ProfileResponse>
            {
                Success = true,
                Data = employee,
                Message = "Profile retrieved successfully"
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<ProfileResponse>
            {
                Success = false,
                Message = $"Server error: {ex.Message}"
            };
        }
    }
}