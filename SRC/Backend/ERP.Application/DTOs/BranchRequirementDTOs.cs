using Microsoft.AspNetCore.Http;

namespace ERP.Application.DTOs
{
    public class BranchRequirementDto
    {
        public DateTime RequestDate { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string RequestRaisedBy { get; set; }
        public int RequirementId { get; set; }
        public int Quantity { get; set; }
        public DateTime TAT { get; set; }
        public string ReasonOfRequirement { get; set; }
        public DateTime? LastServiceAndPurchase { get; set; }
        public decimal Quotation1 { get; set; }
        public decimal Quotation2 { get; set; }
        public decimal Quotation3 { get; set; }
        public IFormFile BranchQuotationFile1 { get; set; }
        public IFormFile BranchQuotationFile2 { get; set; }
        public IFormFile BranchQuotationFile3 { get; set; }
        public string Remarks { get; set; }
        public string UserCode { get; set; }
    }

    public class BranchInfoDto
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Zone { get; set; }
    }

    public class RequirementMasterDto
    {
        public int RequirementId { get; set; }
        public string Requirement { get; set; }
    }

    public class BranchRequirementGridDto
    {
        public int Id { get; set; }
        public DateTime RequestDate { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string RequestRaisedBy { get; set; }
        public string Requirement { get; set; }
        public int Quantity { get; set; }
        public DateTime TAT { get; set; }
        public string ReasonOfRequirement { get; set; }
        public DateTime? LastServiceAndPurchase { get; set; }
        public decimal Quotation1 { get; set; }
        public decimal Quotation2 { get; set; }
        public decimal Quotation3 { get; set; }
        public string BranchQuotationFile1 { get; set; }
        public string BranchQuotationFile2 { get; set; }
        public string BranchQuotationFile3 { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
    }

    public class SaveBranchRequirementResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Result { get; set; }
    }

    public class FileUploadResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string FileName { get; set; }
    }

    public class EmailNotificationDto
    {
        public string Requirement { get; set; }
        public string ReasonRequirement { get; set; }
        public string Branch { get; set; }
        public string Zone { get; set; }
        public string RequestRaisedBy { get; set; }
    }
}