using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class UpdateEinvoicePinCommand : IRequest<ApiResponseDto<string>>
    {
        public decimal? Pincode { get; set; }
        public string? GstNumber { get; set; }
    }
}
