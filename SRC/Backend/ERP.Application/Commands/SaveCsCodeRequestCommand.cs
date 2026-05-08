using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Commands
{
    public class SaveCsCodeRequestCommand : IRequest<bool>
    {
        public string RequestBranch { get; set; }
        public string CustomerName { get; set; }
        public string PanNumber { get; set; }
        public string GstNumber { get; set; }
        public string CustomerType { get; set; }
        public string ContractCustomer { get; set; }

        public string ResponsibleBranches { get; set; }
        public string Modes { get; set; }
        public string DeliveryBranches { get; set; }

        public string Address { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string PinCode { get; set; }
        public string Email { get; set; }
        public string BookingBranch { get; set; }

        public string MinLoad { get; set; }
        public string Product { get; set; }
        public string FreightBasis { get; set; }
        public string CreditTerms { get; set; }
        public string Remarks { get; set; }

        public string CorpCustCode { get; set; }
        public string UserCode { get; set; }
    }
}
