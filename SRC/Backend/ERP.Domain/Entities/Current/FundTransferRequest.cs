using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FundTransferRequest
{
    public int? Id { get; set; }

    public string? Fundid { get; set; }

    public string? Branch { get; set; }

    public DateTime? RequisitionDate { get; set; }

    public decimal? FundAmount { get; set; }

    public string? NatureOfExpense { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ApprovedByL1 { get; set; }

    public DateTime? ApprovedDateL1 { get; set; }

    public string? Status { get; set; }

    public string? ApprovedByL2 { get; set; }

    public DateTime? ApprovedDateL2 { get; set; }

    public string? ApprovedAmtL1 { get; set; }

    public string? ApprovedAmtL2 { get; set; }

    public int? NatureId { get; set; }
}
