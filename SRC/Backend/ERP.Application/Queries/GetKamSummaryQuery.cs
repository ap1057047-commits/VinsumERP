using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record GetKamSummaryQuery(
    string UserType,
    string UserCode,
    string CustomerCode)
    : IRequest<List<KamSummaryRowDto>>;
}
