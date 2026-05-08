using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class FleetExpenseMaster
    {
        [Required]
        [Key]
        [Column(TypeName = "nvarchar(15)")]
        public string VehicleNo { get; set; } = string.Empty;

        [Column(TypeName = "nvarchar(50)")]
        public string? ExpenseType { get; set; }

        public int? TotalExpAmt { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? MonthlyExpAmt { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? DailyExpAmt { get; set; }

        [Column(TypeName = "date")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? EndDate { get; set; }

        [Column(TypeName = "nvarchar(15)")]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        [Column(TypeName = "nvarchar(15)")]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [Column(TypeName = "varchar(5)")]
        public string? BranchFlag { get; set; }
    }
}
