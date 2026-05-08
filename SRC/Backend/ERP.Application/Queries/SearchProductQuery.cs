using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public class SearchProductQuery : IRequest<List<string>>
    {
        public string PrefixText { get; set; }

        public int Count { get; set; }

        public bool IsLooseKitAllowed { get; set; }
    }
}
