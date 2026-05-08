using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Application.DTOs;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, ApiResponse<string>>
{
    private readonly ERPContext _context;

    public UpdateProfileCommandHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse<string>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrEmpty(request.UserCode) || 
                string.IsNullOrEmpty(request.Email) || 
                string.IsNullOrEmpty(request.Mobile))
            {
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "UserCode, Email, and Mobile are required"
                };
            }

            var employee = await _context.EmployeeMasters
                .FirstOrDefaultAsync(e => e.UserCode == request.UserCode, cancellationToken);

            if (employee == null)
            {
                return new ApiResponse<string>
                {
                    Success = false,
                    Message = "User not found"
                };
            }

            employee.EmailId = request.Email;
            employee.MobileNo = request.Mobile;

            await _context.SaveChangesAsync(cancellationToken);

            return new ApiResponse<string>
            {
                Success = true,
                Message = "Saved successfully"
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<string>
            {
                Success = false,
                Message = $"Server error: {ex.Message}"
            };
        }
    }
}