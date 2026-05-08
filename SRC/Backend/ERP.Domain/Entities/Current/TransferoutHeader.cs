using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TransferoutHeader
{
    public int RequestNo { get; set; }

    public int? FromCustomer { get; set; }

    public int? ToCustomer { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateOnly? OnDate { get; set; }

    public string LrNo { get; set; } = null!;

    public string TransporterName { get; set; } = null!;

    public string RefPoNo { get; set; } = null!;

    public DateTime? CreatedOn { get; set; }

    public DateOnly? TransferOutDate { get; set; }
}
