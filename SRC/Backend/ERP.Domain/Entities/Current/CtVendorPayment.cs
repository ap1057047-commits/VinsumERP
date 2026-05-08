using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtVendorPayment
{
    public int Id { get; set; }

    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public int? BillNo { get; set; }

    public string? VendorCode { get; set; }

    public string? VendorName { get; set; }

    public string? VendorAddress { get; set; }

    public string? Gstin { get; set; }

    public int? ExpenseBasisCode { get; set; }

    public string? ExpenseBasis { get; set; }

    public int? LabourQty { get; set; }

    public int? GuardQty { get; set; }

    public decimal? TotalWeight { get; set; }

    public decimal? BillAmt { get; set; }

    public decimal? GstAmt { get; set; }

    public decimal? TotalAmt { get; set; }

    public decimal? CostPerLabour { get; set; }

    public decimal? WeightPerHead { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public string? OtherEquipmentAvl { get; set; }

    public string? Utr { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }
}
