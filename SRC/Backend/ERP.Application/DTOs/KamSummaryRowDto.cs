using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class KamSummaryRowDto
    {
        public string? Branch { get; set; }
        public string? CustomerName { get; set; }
        public string? KamPerson { get; set; }
        public string? SalesPerson { get; set; }
        public string? Manager { get; set; }
        public decimal MonthlyContractedValue { get; set; }
        public decimal MonthlyPotentialValue { get; set; }
    }
}
