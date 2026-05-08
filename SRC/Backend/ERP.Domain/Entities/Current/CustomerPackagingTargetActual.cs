using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerPackagingTargetActual
{
    public string? FromBranch { get; set; }

    public int? FromCustomer { get; set; }

    public string? ToBranch { get; set; }

    public int? ToCustomer { get; set; }

    public string? PartNumber { get; set; }

    public string? PartName { get; set; }

    public int? InventoryCycle { get; set; }

    public int? FlowSystemId { get; set; }

    public string? FlowId { get; set; }

    public int? FlowSystemPartId { get; set; }

    public int? RpeTypeMasterId { get; set; }

    public int? RpeKitId { get; set; }

    public int? Deploy { get; set; }

    public int? TargetIssue { get; set; }

    public int? TargetCollection { get; set; }

    public int? TargetTransfer { get; set; }

    public int? TargetReturn { get; set; }

    public decimal? TargetBill { get; set; }

    public int? ActualIssue { get; set; }

    public int? ActualCollection { get; set; }

    public int? ActualTransfer { get; set; }

    public int? ActualReturn { get; set; }

    public decimal? ActualBill { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
