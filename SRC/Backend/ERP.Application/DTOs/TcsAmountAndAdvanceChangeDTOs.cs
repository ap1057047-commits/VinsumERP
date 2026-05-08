namespace ERP.Application.DTOs
{


    public class TcsFinancialDataResponse
    {
        public List<FinLiabilityHeaderDto> FinLiabilityHeader { get; set; } = new();
        public List<FinLiabilityLineDto> FinLiabilityLines { get; set; } = new();
        public List<FinGlTransLineDto> FinGlLines { get; set; } = new();
        public List<FinGlTransHeaderDto> FinGlHeaders { get; set; } = new();
    }

    public class RecordCount
    {
        public int Count { get; set; }
    }
    public class FinLiabilityHeaderDto
    {
        public int? FinancialYear { get; set; }
        public string? BranchCode { get; set; }
        public string? LiabilityId { get; set; }
        public string? LiabilityDate { get; set; }
        public string? LiabilityType { get; set; }
        public string? SupplierId { get; set; }
        public string? LiabilityRefNo { get; set; }
        public string? LiabilityRefDate { get; set; }
        public string? InvoiceRefNo { get; set; }
        public string? InvoiceRefDate { get; set; }
        public decimal? TotalInvoiceAmount { get; set; }
        public decimal? TotalDeduction { get; set; }
        public decimal? TotalStaxAmount { get; set; }
        public decimal? TotalTdsAmount { get; set; }
        public decimal? TotalOtherAmount { get; set; }
        public string? ServiceType { get; set; }
        public string? TdsReference { get; set; }
        public decimal? TdsRate { get; set; }
        public decimal? Kkcess { get; set; }
        public decimal? Sbcess { get; set; }
        public string? PrepayAllowed { get; set; }
        public decimal? MaxPrepayAmount { get; set; }
        public string? PaymentBranch { get; set; }
        public string? PaymentFlag { get; set; }
        public string? PaymentDate { get; set; }
        public string? PaidTo { get; set; }
        public decimal? PaymentAmount { get; set; }
        public int? DocNo { get; set; }
        public string? DocDate { get; set; }
        public int? DayBookId { get; set; }
        public string? DayBookBranch { get; set; }
        public string? DayBookDate { get; set; }
        public int? CbsNo { get; set; }
        public string? CbsFromDate { get; set; }
        public string? CbsToDate { get; set; }
        public string? LiabilityApprovedBy { get; set; }
        public string? LiabilityApprovedDate { get; set; }
        public string? DocStatus { get; set; }
        public string? AdminRemarks { get; set; }
        public string? EntryBy { get; set; }
        public string? EntryDate { get; set; }
        public string? UpdateBy { get; set; }
        public string? UpdateDate { get; set; }
        public decimal? Cgst { get; set; }
        public decimal? Sgst { get; set; }
        public decimal? Igst { get; set; }
        public string? ReverseGst { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? LiabilityAccount { get; set; }

    }

    public class FinLiabilityLineDto
    {
        public int? FinancialYear { get; set; }
        public string? BranchCode { get; set; }
        public string? LiabilityId { get; set; }
        public string? LiabilityDate { get; set; }
        public string? LiabilityType { get; set; }
        public string? SupplierId { get; set; }
        public string? LiabilityRefNo { get; set; }
        public string? LiabilityRefDate { get; set; }
        public string? InvoiceRefNo { get; set; }
        public string? InvoiceRefDate { get; set; }
        public string? InvoiceNo { get; set; }
        public string? InvoiceDate { get; set; }
        public int? LiabilitySr { get; set; }
        public decimal? InvoiceAmount { get; set; }
        public decimal? StaxAmount { get; set; }
        public decimal? TdsAmount { get; set; }
        public decimal? OtherTaxAmount { get; set; }
        public string? Narration { get; set; }
        public decimal? Deduction { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? InvoicePrepayAllowed { get; set; }
        public decimal? InvoicePrepayAmt { get; set; }
        public decimal? AppInvoiceAmount { get; set; }
        public decimal? AppStaxAmount { get; set; }
        public decimal? Kkcess { get; set; }
        public decimal? Sbcess { get; set; }
        public decimal? AppTdsAmount { get; set; }
        public decimal? AppOtherTaxAmount { get; set; }
        public decimal? AppDeduction { get; set; }
        public decimal? AppTotalAmount { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovedDate { get; set; }
        public string? LiabilityAccount { get; set; }
        public string? PaymentFlag { get; set; }
        public string? PaymentDate { get; set; }
        public decimal? PaymentAmount { get; set; }
        public int? DocNo { get; set; }
        public string? DocDate { get; set; }
        public int? DayBookId { get; set; }
        public string? DatBookDate { get; set; }
        public int? CbsNo { get; set; }
        public string? CbsFromDate { get; set; }
        public string? CbsToDate { get; set; }
        public int? CbsSrNo { get; set; }
        public string? DocStatus { get; set; }
        public string? AdminRemarks { get; set; }
        public string? EntryBy { get; set; }
        public string? EntryDate { get; set; }
        public string? UpdateBy { get; set; }
        public string? UpdateDate { get; set; }
        public string? LiabilityExpRef { get; set; }
        public decimal? PrepayPaidAmount { get; set; }
        public string? PrePaymentStatus { get; set; }
        public decimal? Cgst { get; set; }
        public decimal? Sgst { get; set; }
        public decimal? Igst { get; set; }
        public string? CostCode { get; set; }
        public string? CostCodeDesc { get; set; }
        public int? CostCenterId { get; set; }
        public string? ReverseGst { get; set; }
        public int? CostCodeType { get; set; }
        public string? CostCodeBranch { get; set; }
        public string? CgstAccountCode { get; set; }
        public string? SgstAccountCode { get; set; }
        public string? IgstAccountCode { get; set; }

    }


    public class FinGlTransLineDto
    {
        public int? FinancialYear { get; set; }
        public string? BranchCode { get; set; }
        public string? DocType { get; set; }
        public string? DocDate { get; set; }
        public int? DocNo { get; set; }
        public int? DocMonth { get; set; }
        public string? DocRef { get; set; }
        public int? DocSerialNo { get; set; }
        public string? PayMode { get; set; }
        public string? BankAccountCode { get; set; }
        public string? BankAccountNo { get; set; }
        public string? ChqRefNo { get; set; }
        public string? ChqRefDate { get; set; }
        public string? AccountCode { get; set; }
        public string? AccountingRef { get; set; }
        public string? PaidReceivedFrom { get; set; }
        public string? SubLedgerCode { get; set; }
        public decimal? DebitAmount { get; set; }
        public decimal? CreditAmount { get; set; }
        public decimal? AppExpIncomeAmount { get; set; }
        public string? Narration { get; set; }
        public int? CbsNo { get; set; }
        public string? CbsFromDate { get; set; }
        public string? CbsToDate { get; set; }
        public int? CbsSerialNo { get; set; }
        public string? PayDate { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalFlag { get; set; }
        public string? ApprovalDate { get; set; }
        public string? CertifiedBy { get; set; }
        public string? CertifiedFlag { get; set; }
        public string? CertifiedDate { get; set; }
        public string? EntryBy { get; set; }
        public string? EntryDate { get; set; }
        public string? UpdateBy { get; set; }
        public string? UpdateDate { get; set; }
        public string? AdminRemarks { get; set; }
        public string? DocStatus { get; set; }
        public int? DaybookId { get; set; }
        public string? DaybookFromDate { get; set; }
        public string? DaybooksTodate { get; set; }
        public decimal? Cgst { get; set; }
        public decimal? Sgst { get; set; }
        public decimal? Igst { get; set; }
        public string? CostCode { get; set; }
        public string? CostCodeDesc { get; set; }
        public int? CostCenterId { get; set; }
        public string? Indicator { get; set; }
        public int? CostCodeType { get; set; }
        public string? CostCodeBranch { get; set; }
        public string? PayType { get; set; }

    }


    public class FinGlTransHeaderDto
    {
        public int? FinancialYear { get; set; }
        public string? BranchCode { get; set; }
        public string? DocType { get; set; }
        public string? DocDate { get; set; }
        public int? DocNo { get; set; }
        public int? DocMonth { get; set; }
        public string? DocRef { get; set; }
        public string? PayMode { get; set; }
        public string? PaidReceivedFrom { get; set; }
        public int? CbsNo { get; set; }
        public string? CbsFromDate { get; set; }
        public string? CbsToDate { get; set; }
        public string? PayDate { get; set; }
        public decimal? ExpIncomeAmount { get; set; }
        public decimal? AppExpIncomeAmount { get; set; }
        public decimal? TotalTaxes { get; set; }
        public decimal? AppTotalTaxes { get; set; }
        public string? ApprovedBy { get; set; }
        public string? ApprovalFlag { get; set; }
        public string? ApprovalDate { get; set; }
        public string? CertifiedBy { get; set; }
        public string? CertifiedFlag { get; set; }
        public string? CertifiedDate { get; set; }
        public string? ChequeRefNo { get; set; }
        public string? ChequeRefDate { get; set; }
        public string? BankAccountCode { get; set; }
        public string? BankAccountNo { get; set; }
        public string? PanNo { get; set; }
        public string? PayToBank { get; set; }
        public string? PayToBankAccountNo { get; set; }
        public string? PayToIfscCode { get; set; }
        public string? PaymentDate { get; set; }
        public string? PaymenyRealiseDate { get; set; }
        public int? DaybookId { get; set; }
        public string? DaybookFromDate { get; set; }
        public string? DaybooksTodate { get; set; }
        public string? EntryBy { get; set; }
        public string? EntryDate { get; set; }
        public string? AdminRemarks { get; set; }
        public string? DocStatus { get; set; }
        public string? UpdateBy { get; set; }
        public string? UpdateDate { get; set; }
        public decimal? Cgst { get; set; }
        public decimal? Sgst { get; set; }
        public decimal? Igst { get; set; }
        public string? PayType { get; set; }

    }

}
