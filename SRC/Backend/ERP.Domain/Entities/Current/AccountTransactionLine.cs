using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccountTransactionLine
{
    public int Id { get; set; }

    public long VoucherNo { get; set; }

    public int? AccountId { get; set; }

    public string? AccountCode { get; set; }

    public string? DrCrFlag { get; set; }

    public decimal DrAmount { get; set; }

    public decimal CrAmount { get; set; }

    public int? CompanyId { get; set; }

    public string? FinancialYear { get; set; }
}
