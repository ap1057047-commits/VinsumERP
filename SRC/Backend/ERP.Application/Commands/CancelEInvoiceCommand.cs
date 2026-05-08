using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class CancelEInvoiceCommand : IRequest<ApiResponseDto<object>>
    {
        public string Type { get; set; } = string.Empty;
        public string GroupInvoiceNumber { get; set; } = string.Empty;
        public string UserCode { get; set; } = string.Empty;
    }
}
