using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FatPoHdrHistory
{
    public long? Podv { get; set; }

    public string? Pobr { get; set; }

    public int Pono { get; set; }

    public DateTime? Podt { get; set; }

    public string? VndrName { get; set; }

    public long? VndrCode { get; set; }

    public string? VndrPan { get; set; }

    public string? VndrGstin { get; set; }

    public string? SupStcd { get; set; }

    public int? SupGstno { get; set; }

    public string? SupState { get; set; }

    public string? QuationNo { get; set; }

    public string? ContPname { get; set; }

    public long? ContPmbl { get; set; }

    public DateTime? DlyDate { get; set; }

    public string? YearDesc { get; set; }

    public string? CancelFlg { get; set; }

    public string? Subject { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? TcsFlg { get; set; }

    public double? TotlAmnt { get; set; }

    public double? TcsAmnt { get; set; }

    public double? NetAmnt { get; set; }

    public string? PoNumber { get; set; }

    public string? VendorAddress { get; set; }

    public string? VendorMailId { get; set; }

    public string? Remark { get; set; }

    public string? InvUrl { get; set; }

    public long? InvoiceNo { get; set; }

    public DateTime? InvoiceDate { get; set; }
}
