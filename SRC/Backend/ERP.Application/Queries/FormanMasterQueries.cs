using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetAllForemenQuery() : IRequest<List<ForemanDetails>>;


    public record GetForemenDetailsByIdQuery(long forManId) : IRequest<ForemanDetails>;
}
