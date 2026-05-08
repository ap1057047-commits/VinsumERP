using System;

namespace ERP.Application.DTOs
{
    public class HrmLabourMastDto
    {
        public int? LabourId { get; set; }
        public int? DivCode { get; set; }
        public string? BranchCode { get; set; }
        public string? VendorCode { get; set; }
        public string? LCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? Doj { get; set; }
        public string? LabourType { get; set; }
        public string? LPassword { get; set; }
        public string? Uom { get; set; }
        public string? Longitude { get; set; }
        public string? Latitude { get; set; }
        public string? Address { get; set; }
        public string? PanNo { get; set; }
        public string? AdhaarNo { get; set; }
        public string? MobileNo { get; set; }
        public string? ActiveStatus { get; set; }
        public string? LocVarified { get; set; }
        public string? PicVarified { get; set; }
        public string? SelfPunchFlag { get; set; }
        public string? SupervisorId { get; set; }
        public string? ShiftFrom { get; set; }
        public string? ShiftTo { get; set; }
        public decimal? LAmount { get; set; }
        public string? BankBranch { get; set; }
        public string? BankName { get; set; }
        public string? IfscCode { get; set; }
        public string? AccountNo { get; set; }
        public string? BiomaxCode { get; set; }
        public string? ImgPath { get; set; }
        public string? UserFcmToken { get; set; }
        public DateTime? Dol { get; set; }
        public string? ZoneSupervisor { get; set; }
        public string? Cosine { get; set; }
        public string? RequestedImg { get; set; }
        public string? EmplId { get; set; }
        public string? AadhaarImg { get; set; }
    }
}