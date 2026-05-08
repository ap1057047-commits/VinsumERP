using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public class GetYearlyBusinessPerformanceQuery
    : IRequest<List<Dictionary<string, object>>>
    {
        public string FromDate { get; set; } = "";
        public string ToDate { get; set; } = "";
        public string Zone { get; set; } = "";
        public string Branch { get; set; } = "";
    }
}
