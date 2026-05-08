using System;

namespace ERP.Domain.Entities.Current
{
    public class HRT_EXPERIENCE_MAST
    {
        public int? DIV_CODE { get; set; }
        public int? ID { get; set; }
        public string? EMPLID { get; set; }
        public string? COMPANY_NAME { get; set; }
        public string? DESIGNATION { get; set; }
        public string? JOB_DESC { get; set; }
        public DateTime? START_DATE { get; set; }
        public DateTime? END_DATE { get; set; }
        public string? AUD_USER { get; set; }
        public DateTime? AUD_DATE { get; set; }
        public string? LAST_UPD_USER { get; set; }
        public DateTime? LAST_UPD_DATE { get; set; }
    }
}
