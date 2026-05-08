using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record DeleteCustomerContractFileQuery(
        string CustomerCode,
        string ContractNo,
        string UserCode
    ) : IRequest<bool>;
}
