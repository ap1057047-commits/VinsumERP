using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Commands
{
    public class SaveCustomerContactsCommand : IRequest<bool>
    {
        public string CustomerCode { get; set; }
        public string UserCode { get; set; }
        public List<CustomerContactDto> Rows { get; set; }
    }
}
