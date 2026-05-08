namespace ERP.Application.DTOs
{
    public class InterBranchFundTransferDTOs
    {
    }


    public class FinancialYearDetails
    {
        public int FinancialYear { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }

    public class DocumentTypeDetails
    {
        public string DocDetails { get; set; }
        public string DocType { get; set; }
    }

    public class BankAccountDetails
    {
        public string BankAccountNumber { get; set; }
        public string BankAccountCode { get; set; }
        public string GL_ACCOUNT_DESC { get; set; }

    }
 
}
