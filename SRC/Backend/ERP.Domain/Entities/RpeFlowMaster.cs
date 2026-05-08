using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class RpeFlowMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Srno { get; set; }

        [StringLength(10)]
        public string? FromBranch { get; set; }

        public int? FromCustomer { get; set; }

        [StringLength(10)]
        public string? ToBranch { get; set; }

        public int? ToCustomer { get; set; }

        [StringLength(50)]
        public string? PartNumber { get; set; }

        [StringLength(100)]
        public string? PartName { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AverageWt { get; set; }

        public int? AverageUnit { get; set; }

        public int? MinWt { get; set; }

        public int? MaxWt { get; set; }

        public int? CnorDays { get; set; }

        public int? FwDays { get; set; }

        public int? WhDays { get; set; }

        public int? CneeDays { get; set; }

        public int? ReturnDays { get; set; }

        public int? InventoryCycle { get; set; }

        [Required]
        public int FlowSystemId { get; set; }

        [Required]
        [StringLength(100)]
        public string FlowId { get; set; } = string.Empty;

        [StringLength(10)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(10)]
        public string? ModifyBy { get; set; }

        public DateTime? ModifyDate { get; set; }

        [Required]
        public int FlowSystemPartId { get; set; }

        public int? RpeTypeMasterId { get; set; }

        [Required]
        public int RpeKitId { get; set; }

        public int? Qty { get; set; }

        public int? RpeKitDeployed { get; set; }

        [StringLength(20)]
        public string? Division { get; set; }

        public int? TgtCnorStock { get; set; }

        public int? TgtFwStock { get; set; }

        public int? TgtWhStock { get; set; }

        public int? TgtCneeStock { get; set; }

        public int? TgtReturnStock { get; set; }

        public int? PerDayTransaction { get; set; }

        public int? IssueBranchDays { get; set; }

        public int? IssueButNotRecivedDays { get; set; }

        public int? ConsignorDays { get; set; }

        public int? ConsignorToWareHouseInTransitDays { get; set; }

        public int? WareHouseDays { get; set; }

        public int? WareHouseToOemInTransitDays { get; set; }

        public int? OemDays { get; set; }

        public int? OemEmptyDays { get; set; }

        public int? CollectionBranchDays { get; set; }

        public int? ReturnIntransitDays { get; set; }

        public int? InventoryCycleNew { get; set; }

        public int? TgtIssueBranchQty { get; set; }

        public int? TgtIssueButNotRecivedQty { get; set; }

        public int? TgtConsignorQty { get; set; }

        public int? TgtConsignorToWareHouseInTransitQty { get; set; }

        public int? TgtWareHouseQty { get; set; }

        public int? TgtWareHouseToOemInTransitQty { get; set; }

        public int? TgtOemQty { get; set; }

        public int? TgtOemEmptyQty { get; set; }

        public int? TgtCollectionBranchQty { get; set; }

        public int? TgtReturnIntransitQty { get; set; }

        public int? PerDatTransaction { get; set; }

        [StringLength(1)]
        [Column(TypeName = "char(1)")]
        public string? IsWorking { get; set; } = "Y";

        public int? FlowUniqueId { get; set; }
    }
}