using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record DocketSearchQuery(long DocketNo) : IRequest<List<DocketNoDetails>>;
}
