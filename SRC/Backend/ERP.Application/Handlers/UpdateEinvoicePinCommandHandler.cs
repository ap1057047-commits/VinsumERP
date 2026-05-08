using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class UpdateEinvoicePinCommandHandler : IRequestHandler<UpdateEinvoicePinCommand, ApiResponseDto<string>>
    {
        private readonly ERPContext _context;

        public UpdateEinvoicePinCommandHandler(ERPContext context)
        {
            _context = context;
        }
        public async Task<ApiResponseDto<string>> Handle(UpdateEinvoicePinCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var sql2 = @"UPDATE CUSTOMER_EINVOICE SET PINCODE " + command.Pincode + @"
                WHERE GSTIN = " + command.GstNumber;
                await _context.Database.ExecuteSqlRawAsync(sql2);
                return new ApiResponseDto<string>
                {
                    Success = true,
                    Message = "Pincode updated successfully."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }

        }
    }
}
