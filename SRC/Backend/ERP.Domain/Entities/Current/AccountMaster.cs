using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccountMaster
{
    public int Id { get; set; }

    public string AccountCode { get; set; } = null!;

    public int AccountId { get; set; }

    public string AccountName { get; set; } = null!;

    public string AccountType { get; set; } = null!;

    public decimal OpeningBalance { get; set; }

    public string OpeningBalanceType { get; set; } = null!;

    public int GroupId { get; set; }

    public DateOnly? OpeningDate { get; set; }

    public string? Remark { get; set; }

    public int? CompanyId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? IsActive { get; set; }
}
