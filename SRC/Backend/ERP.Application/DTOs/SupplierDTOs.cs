namespace ERP.Application.DTOs
{
    public class SupplierMasterDto
    {
        public int DivCode { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string SupplierCode { get; set; }
        public long? ConsSuppCode { get; set; }
        public string ConsSuppName { get; set; }
        public string SupplierNamePan { get; set; }
        public string SupplierNameNonPan { get; set; }
        public string TanNo { get; set; }
        public DateOnly? ContractFromDate { get; set; }
        public string CompanyType { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string StateCode { get; set; }
        public int? PinCode { get; set; }
        public string Country { get; set; }
        public string? StdCode { get; set; }
        public string? Landline1 { get; set; }
        public string? Landline2 { get; set; }
        public string? FaxNo { get; set; }
        public string? MobileNo { get; set; }
        public string EmailId { get; set; }
        public string DealingPerson { get; set; }
        public string ApprovalInd { get; set; }
        public string ApprovedUser { get; set; }
        public DateOnly? ApprovalDate { get; set; }
        public string ApprovalRemark { get; set; }
        public string ServiceCode { get; set; }
        public string AadharNo { get; set; }
        public string PassportNo { get; set; }
        public string Status { get; set; }
        public string Blacklisted { get; set; }
        public string BlacklistReason { get; set; }
        public List<int> SelectedServices { get; set; }
    }

    public class ServiceMasterDto
    {
        public string? ServiceCode { get; set; }
        public string ServiceDesc { get; set; }
        public int? SrNo { get; set; }
        public string CostType { get; set; }
        public string Status { get; set; }
        public string PurchaseOrderReq { get; set; }
        public string AdvanceAllowed { get; set; }
        public string DepositReq { get; set; }
        public bool IsSelected { get; set; }
    }

    public class SupplierServiceDto
    {
        public int DivCode { get; set; }
        public string BranchCode { get; set; }
        public int ServiceCode { get; set; }
        public string SupplierCode { get; set; }
        public long? ConsSuppCode { get; set; }
        public string PanNo { get; set; }
        public int SrNo { get; set; }
        public DateOnly? ContractFromDate { get; set; }
        public DateOnly? ContractToDate { get; set; }
        public string Status { get; set; }
        public int? TdsRate { get; set; }
        public string PaymentHold { get; set; }
        public string Gstin { get; set; }
        public string TdsFlag { get; set; }
    }

    public class CreateSupplierRequestDto
    {
        public SupplierMasterDto SupplierMaster { get; set; }
        public List<SupplierServiceDto> SupplierServices { get; set; }
    }

    public class UpdateSupplierRequestDto
    {
        public SupplierMasterDto SupplierMaster { get; set; }
        public List<SupplierServiceDto> SupplierServices { get; set; }
    }

    public class SupplierSearchDto
    {
        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string Status { get; set; }
    }

    public class SupplierListDto
    {
        public int DivCode { get; set; }
        public string PanNo { get; set; }
        public string BranchCode { get; set; }
        public string SupplierCode { get; set; }
        public string SupplierNamePan { get; set; }
        public string City { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string Status { get; set; }
        public string Blacklisted { get; set; }
        public string ApprovalInd { get; set; }
    }
}