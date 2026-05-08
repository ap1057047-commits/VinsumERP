using System.Collections.Generic;
using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetDocketReissueBranchesQuery : IRequest<IReadOnlyList<DocketReissueBranchDto>>;

public record ReissueDocketCommand(string DocketNo, string IssueToBranch, string UpdatedBy)
    : IRequest<DocketReissueResultDto>;




