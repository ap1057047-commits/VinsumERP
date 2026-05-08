using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class CM_MENU_MASTER
    {
        public decimal DIV_CODE { get; set; }  // NUMBER
        public decimal MENU_ID { get; set; }  // NUMBER
        public decimal? PARENT_MENU_ID { get; set; }  // NUMBER (Nullable)
        public decimal SEQUENCE_NO { get; set; }  // NUMBER
        public decimal SR_NO { get; set; }  // NUMBER
        public string MENU_DESC { get; set; }  // VARCHAR2
        public string DESCRIPTION { get; set; }  // VARCHAR2
        public string NAVIGATE_URL { get; set; }  // VARCHAR2
        public string CSSFONT { get; set; }  // VARCHAR2
        public string MENU_STATUS { get; set; }  // VARCHAR2
        public string HUB_FLG { get; set; }  // VARCHAR2
        public string BRANCH_FLG { get; set; }  // VARCHAR2
        public string CONTR_FLG { get; set; }  // VARCHAR2
        public string CRPO_FLG { get; set; }  // VARCHAR2
        public string APP_NAME { get; set; }  // VARCHAR2
        public string VERSION_NO { get; set; }  // VARCHAR2
        public string HELP_FOLDER { get; set; }  // VARCHAR2
        public string HELP_MANUAL_NAME { get; set; }  // VARCHAR2
        public string AUD_USER { get; set; }  // VARCHAR2
        public DateTime? AUD_DATE { get; set; }
    }
}
