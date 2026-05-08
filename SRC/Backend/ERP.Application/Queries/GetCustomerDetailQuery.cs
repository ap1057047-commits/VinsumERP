using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public class GetCustomerDetailQuery : IRequest<string>
    {
        public string CustomerCode { get; set; } = "";
    }
}
