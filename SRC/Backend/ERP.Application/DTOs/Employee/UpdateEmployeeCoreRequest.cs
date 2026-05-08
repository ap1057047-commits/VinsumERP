using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeCoreRequest
    {
        public string? EmplId { get; set; }

        public string? Branch { get; set; }
        public string? Department { get; set; }
        public string? EmailId { get; set; }

        public DateTime DOJ { get; set; }
        public DateTime DOB { get; set; }

        public string? ReportingManager { get; set; }
        public string? IsActive { get; set; }

        public string? MobileNo { get; set; }

        public string? ConL1 { get; set; }
        public string? ConL2 { get; set; }
    }

}
