
namespace ERP.Application.DTOs
{
    public class LoanMasterDto
    {
        public int LoanId { get; set; }
        public int UnitId { get; set; }
        public string? UnitName { get; set; }
        public string? LoanShortName { get; set; } // LOAN_TYPE
        public string? LoanName { get; set; } // LOAN_DESC
        public decimal MaxAmount { get; set; } // MAX_LIMIT
        public int DivCode { get; set; }
        public string? Valid { get; set; }
        public string? UserName { get; set; }
        public string? AudDate { get; set; }
        public string? LastUserName { get; set; }
        public string? LastAudDate { get; set; }
    }
}
