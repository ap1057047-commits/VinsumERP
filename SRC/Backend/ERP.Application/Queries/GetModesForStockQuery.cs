using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetModesForStockQuery : IRequest<List<ModeOption>>
    {
    }
}