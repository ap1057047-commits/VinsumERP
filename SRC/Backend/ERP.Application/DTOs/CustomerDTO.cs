using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class CustomerDTO
    {
        public int Id { get; set; }

        public string Branch { get; set; } = null!;

        public int CustomerCode { get; set; }

        public int? OldCustomerCode { get; set; }

        public string CustomerName { get; set; } = null!;

        public string Type { get; set; } = null!;

        public string? PanNumber { get; set; }

        public string? Gstin { get; set; }

        public string TaxApplicable { get; set; } = null!;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public decimal? PinCode { get; set; }

        public string? Country { get; set; }

        public string? Website { get; set; }

        public string? DealingPerson1 { get; set; }

        public string? EMail1 { get; set; }

        public decimal? LandlineNo1 { get; set; }

        public decimal? MobileNo1 { get; set; }

        public string? DealingPerson2 { get; set; }

        public string? EMail2 { get; set; }

        public decimal? LandlineNo2 { get; set; }

        public decimal? MobileNo2 { get; set; }

        public string IsActive { get; set; } = null!;

        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public string BillPartyStatus { get; set; } = null!;

        public string? RegStatus { get; set; }

        public decimal Cft { get; set; }

        public string FcmFlag { get; set; } = null!;

        public int? CorpCustCode { get; set; }

        public string OutstaningMailFlag { get; set; } = null!;

        public int? CreditDays { get; set; }

        public string? BillingBase { get; set; }

        public string? OemFlag { get; set; }

        public string? ControllingBranch { get; set; }

        public string? FirstSufix { get; set; }

        public string? SecondSufix { get; set; }

        public string? RoundFlag { get; set; }

        public string? VendorCodeNew { get; set; }

        public int? KamEmplid { get; set; }

        public int? SalesPersonEmplid { get; set; }

        public int? ManagerEmplid { get; set; }

        public string? DrsAllowFlag { get; set; }

        public decimal? MonthlyContractedValue { get; set; }

        public decimal? MonthlyPotentialValue { get; set; }

        public int? CompanyId { get; set; }

        public string? VndrCode { get; set; }
    }
}
