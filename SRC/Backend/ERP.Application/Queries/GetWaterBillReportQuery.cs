using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetWaterBillReportQuery : IRequest<List<WaterBillReportDto>>
    {
    }
}