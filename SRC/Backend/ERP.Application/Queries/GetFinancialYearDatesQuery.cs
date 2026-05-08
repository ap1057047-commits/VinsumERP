using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public class GetFinancialYearDatesQuery : IRequest<object>
    {
        public int? FinancialYear { get; set; }
    }
}
