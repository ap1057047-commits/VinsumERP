using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    [Table("CT_IT_ASSET", Schema = "HRMSTEST")]
    public class CtItAsset
    {
        [Column("DIV_CODE")]
        public string? DivCode { get; set; }

        [Column("EMPLID")]
        public string? EmplId { get; set; }

        [Column("ASSET_CODE")]
        public string? AssetCode { get; set; }

        [Column("SERIAL_NO")]
        public string? SerialNo { get; set; }

        [Column("CONFIGURATION")]
        public string? Configuration { get; set; }

        [Column("DOC_PATH")]
        public string? DocPath { get; set; }

        [Column("VENDOR_NAME")]
        public string? VendorName { get; set; }

        [Column("INV_NO")]
        public string? InvNo { get; set; }

        [Column("INV_DATE")]
        public DateTime? InvDate { get; set; }

        [Column("INV_VALUE")]
        public decimal? InvValue { get; set; }

        [Column("RECOVERY_AMT")]
        public decimal? RecoveryAmt { get; set; }

        [Column("APPROVED_BY")]
        public string? ApprovedBy { get; set; }

        [Column("ISSUE_DATE")]
        public DateTime? IssueDate { get; set; }

        [Column("REMARKS")]
        public string? Remarks { get; set; }

        [Column("AUD_USER")]
        public string? AudUser { get; set; }

        [Column("AUD_DATE")]
        public DateTime? AudDate { get; set; }


        
        [Column("RETURN_BY")]
        public string? ReturnBy { get; set; }
        
        [Column("RETURN_DATE")]
        public DateTime? ReturnDate { get; set; }
        
        [Column("LAST_UPD_USER")]
        public string? LastUpdUser { get; set; }
        
        [Column("LAST_UPD_DATE")]
        public DateTime? LastUpdDate { get; set; }

        // Additional columns inferred from legacy code
        // SR_NO seems to be used in updates, likely a unique identifier or part of PK?
        // Legacy update: WHERE DIV_CODE=... AND EMPLID=... AND SR_NO=...
        // But INSERT doesn't show SR_NO. It might be auto-generated or not present in INSERT.
        // Waiting to check if SR_NO is needed. For now, using composite key logic from legacy Insert.
        
        // Actually, looking at legacy UpdateRow: "WHERE ... AND SR_NO= :SR_NO"
        // And Select: "SELECT A.SR_NO ..."
        // So SR_NO exists and is likely a Sequence/Identity.
        [Column("SR_NO")]
        public int? SrNo { get; set; }
    }
}
