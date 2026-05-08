using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetPurchaseRegisterQuery : IRequest<ApiResponseDto<List<PurchaseRegisterDto>>>
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
