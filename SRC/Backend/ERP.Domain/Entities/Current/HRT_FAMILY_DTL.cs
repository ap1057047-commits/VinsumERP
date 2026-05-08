using System;

namespace ERP.Domain.Entities.Current
{
    public class HRT_FAMILY_DTL
    {
        public int? ID { get; set; }
        public int? DIV_CODE { get; set; }
        public string? EMPLID { get; set; }
        public string? MEMBER_NAME { get; set; }
        public string? RELATION { get; set; }
        public string? NOMINEE { get; set; }
        public long? AADHAR_NO { get; set; }
        public string? PAN_NUMBER { get; set; }
        public long? MOB_NO { get; set; }
        public DateTime? DOB { get; set; }
        public string? APPROVED { get; set; }
        public string? AUD_USER { get; set; }
        public DateTime? AUD_DATE { get; set; }
        public string? LAST_UPD_USER { get; set; }
        public DateTime? LAST_UPD_DATE { get; set; }
        public string? EMAIL { get; set; }
    }
}
