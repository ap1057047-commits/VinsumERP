using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetUnreceivedChallansQuery
        : IRequest<List<UnreceivedChallanDto>>
    {
        public string BranchCode { get; set; }
    }
}
