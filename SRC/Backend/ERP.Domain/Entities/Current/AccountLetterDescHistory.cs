using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccountLetterDescHistory
{
    public decimal Letterno { get; set; }

    public string? Branch { get; set; }

    public DateTime? Date { get; set; }

    public string? Pkid { get; set; }

    public decimal? Openingbalance { get; set; }

    public decimal? Closingbalance { get; set; }

    public DateTime? FromDate { get; set; }

    public decimal? TotalCashReceipt { get; set; }

    public decimal? TotalCashPayment { get; set; }

    public string? Loaremark { get; set; }

    public int? Nos1000 { get; set; }

    public int? Amt1000 { get; set; }

    public int? Nos500 { get; set; }

    public int? Amt500 { get; set; }

    public int? Nos100 { get; set; }

    public int? Amt100 { get; set; }

    public int? Nos50 { get; set; }

    public int? Amt50 { get; set; }

    public int? Nos20 { get; set; }

    public int? Amt20 { get; set; }

    public int? Nos10 { get; set; }

    public int? Amt10 { get; set; }

    public int? Nos05 { get; set; }

    public int? Amt05 { get; set; }

    public int? Noscoin { get; set; }

    public int? Amtcoin { get; set; }

    public int? Totalver { get; set; }

    public string? TransferFlag { get; set; }

    public DateTime? TransferDate { get; set; }
}
