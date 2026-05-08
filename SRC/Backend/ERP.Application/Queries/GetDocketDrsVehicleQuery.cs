using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetDocketDrsVehicleQuery : IRequest<ApiResponseDto<List<DocketDrsVehicleDto>>>
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
