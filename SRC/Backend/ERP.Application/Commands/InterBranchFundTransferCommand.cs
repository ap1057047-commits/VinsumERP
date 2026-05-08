using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class InterBranchFundTransferCommand : IRequest<CommonResponse>
    {
        public int FinancialYear { get; set; }
        public string BranchCode { get; set; }
        public string DocumentType { get; set; }
        public string DocumentDate { get; set; }
        public string PaymentMode { get; set; }
        public string BankAccountCode { get; set; }
        public string ToBranchCode { get; set; }
        public string BankAccountNumber { get; set; }
        public string ChequeRefNumber { get; set; }
        public string ChequeRefDate { get; set; }
        public double Amount { get; set; }
        public string Narration { get; set; }
        public string LoginBranch { get; set; }
        public string UserCode { get; set; }
        public string PayType { get; set; }
    }

    public class InterBranchFundTransferUpdateCommand : IRequest<CommonResponse>
    {
        public int FinancialYear { get; set; }
        public string BranchCode { get; set; }
        public string DocumentNumber { get; set; }
        public string DocumentType { get; set; }
        public string DocumentDate { get; set; }        
        public string BankAccountNumber { get; set; }
        public string ChequeRefNumber { get; set; }
        public string ChequeRefDate { get; set; }        
        public string Narration { get; set; }
       
    }



}
