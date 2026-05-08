using MediatR;

namespace ERP.Application.Commands
{
    public record SaveBranchRequirementsCommand(
        string RequirementType,
        string RequirementName,
        string CreatedBy
    ) : IRequest<string>;
}
