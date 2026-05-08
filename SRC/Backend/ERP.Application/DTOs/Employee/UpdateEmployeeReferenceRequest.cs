using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeReferenceRequest
    {
        [JsonPropertyName("emplId")]
        public string EmplId { get; set; }

        [JsonPropertyName("divCode")]
        public int DivCode { get; set; }

        [JsonPropertyName("updatedBy")]
        public string UpdatedBy { get; set; }
        
        [JsonPropertyName("reference")]
        public ReferenceDetailDto Reference { get; set; }
    }

    public class ReferenceDetailDto
    {
        [JsonPropertyName("referenceId")]
        public string? ReferenceId { get; set; }

        [JsonPropertyName("relation")]
        public string? Relation { get; set; }

        [JsonPropertyName("referredBy")]
        public string? ReferredBy { get; set; } 

        [JsonPropertyName("mobile")]
        public string? Mobile { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }

        [JsonPropertyName("employeeId")]
        public string? EmployeeId { get; set; } 
    }
}
