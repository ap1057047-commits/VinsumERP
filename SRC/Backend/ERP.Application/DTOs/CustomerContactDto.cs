using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class CustomerContactDto
    {
        public string NAME { get; set; }
        public string DESIGNATION { get; set; }
        public string SITTING_CITY { get; set; }
        public string SITTING_ADDRESS { get; set; }
        public string EMAIL { get; set; }
        public string MOBILE_NO { get; set; }
        public string REMARKS { get; set; }
        public int SRNO { get; set; }
        public string NEWLINE { get; set; }
    }
}
