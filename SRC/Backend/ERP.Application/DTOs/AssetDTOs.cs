using Microsoft.AspNetCore.Http;
using System;

namespace ERP.Application.DTOs
{
    public class AssetAllocationRequestDto
    {
        public string? DivCode { get; set; }
        public string? EmplId { get; set; }
        public string? AssetCode { get; set; }
        public string? SerialNo { get; set; }
        public string? Configuration { get; set; }
        public string? VendorName { get; set; }
        public string? InvNo { get; set; }
        public DateTime? InvDate { get; set; }
        public decimal? InvValue { get; set; }
        public decimal? RecoveryAmt { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? IssueDate { get; set; }
        public string? Remarks { get; set; } // Maps to IssuedPurpose + Remarks combined or just one
        public IFormFile? Doc { get; set; } // For File Upload
        
        // Additional field from Frontend
        public string? IssuedPurpose { get; set; } 
        public int? SrNo { get; set; }
    }

    public class AssetSearchResponseDto
    {
        public string DivCode { get; set; }
        public int? SrNo { get; set; }
        public string EmplId { get; set; }
        public string EmpName { get; set; }
        public string BranchCode { get; set; }
        public string DeptName { get; set; }
        public string SerialNo { get; set; }
        public string AssetName { get; set; }
        public string AssetCode { get; set; }
        public string Configuration { get; set; }
        public string ApprovedBy { get; set; }
        public string ReturnBy { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Remarks { get; set; }
    }
}
