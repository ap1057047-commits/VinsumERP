using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwayBill1
{
    public string EwbNo { get; set; } = null!;

    public DateTime EwbDate { get; set; }

    public string Status { get; set; } = null!;

    public string GenGstin { get; set; } = null!;

    public string DocNo { get; set; } = null!;

    public DateTime DocDate { get; set; }

    public int DelPinCode { get; set; }

    public int DelStateCode { get; set; }

    public string DelPlace { get; set; } = null!;

    public DateTime? ValidUpto { get; set; }

    public int ExtendedTimes { get; set; }

    public string RejectStatus { get; set; } = null!;

    public string AssignGstin { get; set; } = null!;

    public string? LatestConEway { get; set; }

    public int? ExtExe { get; set; }

    public DateTime? Firstvalidupto { get; set; }

    public DateTime? LastValiduptoUpdatedOn { get; set; }

    public int? InvoiceValue { get; set; }

    public int? TotalQty { get; set; }

    public string? ConsigneeGstin { get; set; }

    public string? DataSource { get; set; }

    public decimal Cgst { get; set; }

    public decimal Sgst { get; set; }

    public decimal Igst { get; set; }

    public decimal NetValue { get; set; }
}
