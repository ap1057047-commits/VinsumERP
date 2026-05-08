using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccountLetterHistory2
{
    public decimal Id { get; set; }

    public DateTime? Date { get; set; }

    public string? Name { get; set; }

    public string? Remark { get; set; }

    public decimal? Cashreceipt { get; set; }

    public decimal? Chqreceipt { get; set; }

    public decimal? Cashpaid { get; set; }

    public decimal? Chqpaid { get; set; }

    public string? Letterno { get; set; }

    public string? Branch { get; set; }

    public string? Type { get; set; }

    public string? Code { get; set; }

    public string? TransferFlag { get; set; }

    public DateTime? TransferDate { get; set; }
}
