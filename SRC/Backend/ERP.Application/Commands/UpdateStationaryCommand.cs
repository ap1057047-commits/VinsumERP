using MediatR;

namespace ERP.Application.Commands
{
    public record UpdateStationaryCommand(
        string BookletNo,
        string IssueBranch,
        string FromSeries,
        string ToSeries,
        string UserCode,
        string UserBranch,
        string BranchPrefix,
        string StationaryType
    ) : IRequest<string>;
}
