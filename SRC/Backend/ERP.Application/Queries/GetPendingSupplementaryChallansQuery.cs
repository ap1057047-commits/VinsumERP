using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetPendingSupplementaryChallansQuery
        : IRequest<List<PendingSupplementaryChallanDto>>
    {
        public string BranchCode { get; set; }
    }
}
