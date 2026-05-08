using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Application.DTOs
{
    public class UnreceivedChallanDto
    {
        public string Zone { get; set; }

        [Column("CLN_NO")]
        public string CLN_NO { get; set; }

        [Column("VEH_NO")]
        public string VEH_NO { get; set; }

        [Column("CLN_DT")]
        public string CLN_DT { get; set; }

        [Column("FROMBRN")]
        public string FROMBRN { get; set; }

        [Column("TOBRN")]
        public string TOBRN { get; set; }

        [Column("CLN WT")]
        public string CLN_WT { get; set; }

        [Column("DWBNO")]
        public string DWBNO { get; set; }
    }
}
