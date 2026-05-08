using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class CM_BRANCH
    {
        public int DIV_CODE { get; set; }
        public string? BRANCH_CODE { get; set; }

        public string? BRANCH_NAME { get; set; }
        public string? TPT_BRANCH { get; set; }
        public string? NON_GROUP_BRANCH { get; set; }
        public string? ACCT_BRANCH { get; set; }
        public string? CRPO_CODE { get; set; }
        public string? ACTR_CODE { get; set; }
        public string? SATELLITE_BRANCH { get; set; }
        public string? BRANCH_TYPE { get; set; }
        public int BRANCH_ACTIVITY { get; set; }
        public int CIRCULAR_NO { get; set; }
        public DateTime CIRCULAR_DATE { get; set; }
        public DateTime BRANCH_OPEN_DATE { get; set; }
        public DateTime BRANCH_CLOSE_DATE { get; set; }
        public string? STATUS { get; set; }
        public string? CROSSING_STN { get; set; }
        public int BRANCH_ID { get; set; }
        public string? MAHINDRA_ZONE { get; set; }
        public string? EWAY_BILL_USER { get; set; }
        public string? EWAY_BILL_PSWD { get; set; }
        public int DOCKET_STRING { get; set; }
        public string? AREA_OFFICE { get; set; }
        public string? BRANCH_ADDRESS { get; set; }
        public string? COUNTRY { get; set; }
        public string? STATE_CODE { get; set; }
        public string? CITY { get; set; }
        public int PIN_CODE { get; set; }
        public string? AREA_NAME { get; set; }
        public string? LATTITUDE { get; set; }
        public string? LONGITUDE { get; set; }
        public int OFFICE_NUMBER { get; set; }
        public int MOBILE_NUMBER { get; set; }

    }
}
