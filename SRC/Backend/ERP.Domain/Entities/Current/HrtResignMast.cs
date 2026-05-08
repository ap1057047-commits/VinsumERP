using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities.Current
{
    [Table("HRT_RESIGN_MAST", Schema = "HRMSTEST")]
    public class HrtResignMast
    {
        [Key]
        [Column("DIV_CODE")]
        public string DivCode { get; set; }

        [Key]
        [Column("EMPLID")]
        public string EmplId { get; set; }

        [Column("BUSINESS_UNIT")]
        public string BusinessUnit { get; set; }

        [Column("MANAGER_ID")]
        public string ManagerId { get; set; }

        [Column("NOTICE_PERIOD")]
        public string NoticePeriod { get; set; }

        [Column("RESIGN_TYPE")]
        public string ResignType { get; set; }

        [Column("RESIGN_DATE")]
        public DateTime? ResignDate { get; set; }

        [Column("REASON")]
        public string Reason { get; set; }

        [Column("SUGGESTION")]
        public string Suggestion { get; set; }

        [Column("LAST_WORKING_DATE")]
        public DateTime? LastWorkingDate { get; set; }

        [Column("AUD_USER")]
        public string AudUser { get; set; }

        [Column("AUD_DATE")]
        public DateTime? AudDate { get; set; } = DateTime.Now;

        [Column("LAST_UPD_USER")]
        public string LastUpdUser { get; set; }

        [Column("LAST_UPD_DATE")]
        public DateTime? LastUpdDate { get; set; } = DateTime.Now;

        [Column("HOD_FLAG")]
        public string HodFlag { get; set; } // A, R

        [Column("HR_FLAG")]
        public string HrFlag { get; set; } // A, R

        [Column("RESIGN_STATUS")]
        public string ResignStatus { get; set; }
    }
}
