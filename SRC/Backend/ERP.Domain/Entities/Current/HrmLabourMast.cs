using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities.Current
{
    [Table("HRM_LABOUR_MAST")]
    public class HrmLabourMast
    {
        public int? LABOUR_ID { get; set; }

        public int? DIV_CODE { get; set; }
        public string? BRANCH_CODE { get; set; }
        public string? VENDOR_CODE { get; set; }
        public string? L_CODE { get; set; }
        public string? FIRST_NAME { get; set; }
        public string? LAST_NAME { get; set; }
        public DateTime? DOJ { get; set; }
        public string? LABOUR_TYPE { get; set; }
        public string? L_PASSWORD { get; set; }
        public string? UOM { get; set; }
        public string? LONGITUDE { get; set; }
        public string? LATITUDE { get; set; }
        public string? ADDRESS { get; set; }
        public string? PAN_NO { get; set; }
        public string? ADHAAR_NO { get; set; }
        public string? MOBILE_NO { get; set; }
        public string? ACTIVE_STATUS { get; set; }
        public string? LOC_VARIFIED { get; set; }
        public string? PIC_VARIFIED { get; set; }
        public string? SELF_PUNCH_FLAG { get; set; }
        public string? SUPERVISOR_ID { get; set; }
        public string? SHIFT_FROM { get; set; }
        public string? SHIFT_TO { get; set; }
        public decimal? L_AMOUNT { get; set; }
        public string? BANK_BRANCH { get; set; }
        public string? BANK_NAME { get; set; }
        public string? IFSC_CODE { get; set; }
        public string? ACCOUNT_NO { get; set; }
        public string? BIOMAX_CODE { get; set; }
        public string? IMG_PATH { get; set; }
        public string? AUD_USER { get; set; }
        public DateTime? AUD_DATE { get; set; }
        public string? LAST_UPD_USER { get; set; }
        public DateTime? LAST_UPD_DATE { get; set; }
        public string? USER_FCM_TOKEN { get; set; }
        public DateTime? DOL { get; set; }
        public string? ZONE_SUPERVISOR { get; set; }
        public string? COSINE { get; set; }
        public string? REQUESTED_IMG { get; set; }
        public string? EMPLID { get; set; }
        public string? AADHAAR_IMG { get; set; }
    }
}
