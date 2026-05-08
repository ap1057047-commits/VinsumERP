using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Commands
{
    public record UpdateKamCommand(
      string CustomerCode,
      string KamEmplid,
      string SalesPersonEmplid,
      string ManagerEmplid,
      string MonthlyContractedValue,
      string MonthlyPotentialvalue,
      string CreatedBy)
    : IRequest<string>;
}
