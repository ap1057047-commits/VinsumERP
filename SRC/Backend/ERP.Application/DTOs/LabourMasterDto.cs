using System;

namespace ERP.Application.DTOs
{
    public class LabourMasterDto
    {
        public int LabourId { get; set; }
        public string? LabourCode { get; set; }
        public string? BusinessUnit { get; set; }
        public string? BranchCode { get; set; }
        public string? VendorCode { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateOnly? Doj { get; set; }
        public string? LabourType { get; set; }
        public string? PanNo { get; set; }
        public string? AadharNo { get; set; }
        public string? AadharDocPath { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public string? BiomaxCode { get; set; }
        public string? ActiveStatus { get; set; }
        public string? SelfPunch { get; set; }
        public string? SupervisorId { get; set; }
        public string? IfscCode { get; set; }
        public string? BankName { get; set; }
        public string? BankBranch { get; set; }
        public string? AccountNumber { get; set; }
        public decimal? Amount { get; set; }
        public string? GeneratedBy { get; set; }
        public DateTime? GeneratedDate { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}
