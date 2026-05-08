using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class FeedbackRowDto
    {
        public string CustBranch { get; set; }
        public string CustName { get; set; }
        public string Address { get; set; }
        public string VisitDate { get; set; }
        public string MobileNo { get; set; }
        public string Remarks { get; set; }
    }
}
