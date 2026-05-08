using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SaveRentCommand : IRequest<SaveRentResponse>
    {
        public string RentAgreementId { get; set; }
        public string FinancialYear { get; set; }
        public string BranchCode { get; set; }
        public string BranchAddress { get; set; }
        public string Owner { get; set; }
        public string OwnerCode { get; set; }
        public string OwnerName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string AgreementRentAmount { get; set; }
        public string AdvanceAmount { get; set; }
        public string SecurityDepositAmount { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public string RentType { get; set; }
        public string Area { get; set; }
    }
}
