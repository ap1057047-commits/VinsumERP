namespace ERP.Application.DTOs
{
    public class RentAgreementDto
    {
        public string RentAgreementId { get; set; } = string.Empty;
        public string FinancialYear { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string BranchAddress { get; set; } = string.Empty;

        public string OwnerCode { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal AgreementRentAmount { get; set; }
        public decimal AdvanceAmount { get; set; }
        public decimal SecurityDepositAmount { get; set; }

        public string RentType { get; set; } = string.Empty;
        public decimal Area { get; set; }

        public string Status { get; set; } = "Y";
    }

    public class RentAgreementResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public byte[]? ExcelData { get; set; }
        public object? Data { get; set; }
    }
}
