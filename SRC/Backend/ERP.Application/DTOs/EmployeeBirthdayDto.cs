using System;
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs
{
    public class EmployeeBirthdayDto
    {
        [JsonPropertyName("emplId")]
        public string? EmplId { get; set; }

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("middleName")]
        public string? MiddleName { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("dateOfBirth")]
        public DateTime? DateOfBirth { get; set; }

        [JsonPropertyName("branchCode")]
        public string? BranchCode { get; set; }

        [JsonPropertyName("branchName")]
        public string? BranchName { get; set; }

        [JsonPropertyName("deptCode")]
        public string? DeptCode { get; set; }

        [JsonPropertyName("deptName")]
        public string? DeptName { get; set; }

        [JsonPropertyName("officeEmail")]
        public string? OfficeEmail { get; set; }

        [JsonPropertyName("personalEmail")]
        public string? PersonalEmail { get; set; }

        [JsonPropertyName("imgPath")]
        public string? ImgPath { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }
    }
}
