using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class KamEditableRowDto
    {
        public string? Branch { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }

        public string? KamEmplid { get; set; }
        public string? SalesPersonEmplid { get; set; }
        public string? ManagerEmplid { get; set; }

        public decimal MonthlyContractedValue { get; set; }
        public decimal MonthlyPotentialValue { get; set; }
    }
}
