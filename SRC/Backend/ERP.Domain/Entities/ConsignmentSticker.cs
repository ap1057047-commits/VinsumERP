using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class ConsignmentSticker
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int DivisionCode { get; set; }

        public string ConsignmentNo { get; set; }

        public string FromBranch { get; set; }

        public string ToBranch { get; set; }

        public int? TotalPackages { get; set; }

        public int? SerialNo { get; set; }

        public DateTime? AuditDate { get; set; }

        public DateTime? ConsignmentDate { get; set; }

        public string VehicleNo { get; set; }

        public string InScan { get; set; }

        public string StickerId { get; set; }

        public string OutScan { get; set; }

        public DateTime? InTime { get; set; }

        public string InAuditUser { get; set; }

        public DateTime? OutTime { get; set; }

        public string OutAuditUser { get; set; }

        public int? ManifestId { get; set; }

        public string ManualScan { get; set; }

        public string DrsFlag { get; set; }

        public DateTime? LoadDate { get; set; }

        public string LoadUser { get; set; }

        public DateTime? UnloadDate { get; set; }

        public string UnloadUser { get; set; }

        public string DrsNo { get; set; }
    }
}
