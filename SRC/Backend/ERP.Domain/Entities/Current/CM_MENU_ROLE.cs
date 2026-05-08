using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class CM_MENU_ROLE
    {
        public decimal DIV_CODE { get; set; }  // NUMBER
        public string DIV_CHAGE { get; set; }  // VARCHAR2
        public string DEPT_CODE { get; set; }  // VARCHAR2
        public string FUNC_CODE { get; set; }  // VARCHAR2
        public string EMP_CODE { get; set; }  // VARCHAR2
        public string APP_NAME { get; set; }  // VARCHAR2
        public decimal MENUE_ID { get; set; }  // NUMBER
        public decimal? PARENT_MENU_ID { get; set; }  // NUMBER (Nullable)
        public decimal SEQUENCE_NO { get; set; }  // NUMBER
        public decimal SR_NO { get; set; }  // NUMBER
        public string SELECT_FLG { get; set; }  // VARCHAR2
        public string UPDATE_FLG { get; set; }  // VARCHAR2
        public string INSERT_FLG { get; set; }  // VARCHAR2
        public string VALID { get; set; }  // VARCHAR2
        public string AUD_USER { get; set; }  // VARCHAR2
        public DateTime? AUD_DATE { get; set; }  // DATE (Nullable)
        public string LAST_UPD_USER { get; set; }  // VARCHAR2
        public DateTime? LAST_UPD_DATE { get; set; }  // DATE (Nullable)
    }
}
