using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public class GetContractSummaryQuery : IRequest<List<Dictionary<string, object>>>
    {
        public string Zone { get; set; }
        public string Branch { get; set; }
        public string CustomerCode { get; set; }
    }
}
