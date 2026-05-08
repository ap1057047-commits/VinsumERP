using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Queries.Common
{
    public record GetLocalBranchesQuery()
        : IRequest<List<BranchDto>>;
}
