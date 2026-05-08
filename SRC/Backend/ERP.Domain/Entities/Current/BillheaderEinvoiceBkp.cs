using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillheaderEinvoiceBkp
{
    public long Groupinvnumber { get; set; }

    public string? Ackno { get; set; }

    public DateTime? Ackdt { get; set; }

    public string? Irn { get; set; }

    public string? SignedInvoice { get; set; }

    public string? SignedQrcode { get; set; }

    public string? Ewbno { get; set; }

    public DateTime? Ewbdt { get; set; }

    public DateTime? EwbValidTill { get; set; }

    public string? QrcodeUrl { get; set; }

    public string? EinvoicePdf { get; set; }

    public string? Status { get; set; }

    public string? Requestid { get; set; }

    public string? Sellergstin { get; set; }

    public string? Buyergstin { get; set; }

    public string? Docno { get; set; }

    public string? Doctyp { get; set; }

    public DateOnly? Docdt { get; set; }

    public decimal? Totinvval { get; set; }

    public int? Itemcnt { get; set; }

    public int? Mainhsncode { get; set; }

    public DateTime? Irndt { get; set; }

    public string? IrnBarcode { get; set; }

    public DateTime? EntryOn { get; set; }

    public string? SupplyType { get; set; }

    public string? ChargeType { get; set; }

    public string? IgstOnIntra { get; set; }

    public string? CancelStatus { get; set; }

    public string? CancelIrn { get; set; }

    public DateTime? CancelDate { get; set; }

    public string? CancelBy { get; set; }
}
