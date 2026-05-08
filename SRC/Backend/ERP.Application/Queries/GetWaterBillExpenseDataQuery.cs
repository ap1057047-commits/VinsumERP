using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetWaterBillExpenseDataQuery : IRequest<List<WaterBillExpenseDataDto>>
    {
    }
}