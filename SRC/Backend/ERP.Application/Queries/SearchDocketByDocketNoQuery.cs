using MediatR;

namespace ERP.Application.Queries
{
    public record SearchDocketByDocketNoQuery(string DocketNo) : IRequest<Dictionary<string, object>?>;
}
