using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StSmmBankDetail
{
    public decimal? ConsSuppCode { get; set; }

    public string? SuppPanNo { get; set; }

    public string? SuppBranchCode { get; set; }

    public decimal? SuppSrNo { get; set; }

    public decimal? SuppBnkCode { get; set; }

    public string? SuppBnkName { get; set; }

    public string? SuppBnkBranchName { get; set; }

    public string? SuppAccType { get; set; }

    public string? SuppBnkAccName { get; set; }

    public string? SuppBnkAccNo { get; set; }

    public string? BnkIfscCode { get; set; }

    public string? SuppAccStatus { get; set; }

    public string? BnkMicrCode { get; set; }

    public string? CreatedByBranch { get; set; }

    public string? CreatedByUser { get; set; }

    public DateOnly? CreatedOnDate { get; set; }

    public string? ModifiedByBranch { get; set; }

    public string? ModifiedByUser { get; set; }

    public DateOnly? ModifiedOnDate { get; set; }
}
