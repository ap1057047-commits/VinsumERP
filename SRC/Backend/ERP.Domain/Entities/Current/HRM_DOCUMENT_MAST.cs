using System;

namespace ERP.Domain.Entities.Current
{
    public class HRM_DOCUMENT_MAST
    {
        public int? DIV_CODE { get; set; }
        public int? DOC_ID { get; set; }
        public string? DOC_NAME { get; set; }
        public string? MANDATORY { get; set; }
        public string? AUD_USER { get; set; }
        public DateTime? AUD_DATE { get; set; }
        public string? LAST_UPD_USER { get; set; }
        public DateTime? LAST_UPD_DATE { get; set; }
    }
}
