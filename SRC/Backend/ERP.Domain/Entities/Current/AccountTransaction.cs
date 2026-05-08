using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccountTransaction
{
    public int Id { get; set; }

    public long VoucherNo { get; set; }

    public DateTime? VoucherDate { get; set; }

    public int? AccountId { get; set; }

    public string? AccountCode { get; set; }

    public string? DrCrFlag { get; set; }

    public decimal? DrAmount { get; set; }

    public decimal? CrAmount { get; set; }

    public string? VoucherType { get; set; }

    public string? Narration { get; set; }

    public string? PaymentMethod { get; set; }

    public string? PaymentReferenceNumber { get; set; }

    public DateTime? PaymentDate { get; set; }

    public int? DocumentTypeId { get; set; }

    public string? DocumentNumber { get; set; }

    public string? ApprovalStatus { get; set; }

    public int? CbsNo { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? BranchCode { get; set; }

    public int? CostCenterId { get; set; }

    public int? Ccode { get; set; }

    public int? CompanyId { get; set; }

    public string? FinancialYear { get; set; }

    public string Pkid { get; set; } = null!;
}
