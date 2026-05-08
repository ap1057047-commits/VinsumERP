using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetTcsFinancialDataQuery(string TcsNumber) : IRequest<TcsFinancialDataResponse>;
}
