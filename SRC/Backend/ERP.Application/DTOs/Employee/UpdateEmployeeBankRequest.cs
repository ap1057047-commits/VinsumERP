using System;
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeBankRequest
    {
        [JsonPropertyName("emplId")]
        public string EmplId { get; set; }

        [JsonPropertyName("divCode")]
        public int DivCode { get; set; }

        [JsonPropertyName("bankName")]
        public string? BankName { get; set; }

        [JsonPropertyName("bankBranch")]
        public string? BankBranch { get; set; }

        [JsonPropertyName("ifscCode")]
        public string? IfscCode { get; set; }

        [JsonPropertyName("accountNumber")]
        public string? AccountNumber { get; set; }

        [JsonPropertyName("updatedBy")]
        public string UpdatedBy { get; set; }
    }
}
