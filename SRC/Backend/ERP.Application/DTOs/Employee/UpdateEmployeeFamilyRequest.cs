using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeFamilyRequest
    {
        [JsonPropertyName("emplId")]
        public string EmplId { get; set; }

        [JsonPropertyName("divCode")]
        public int DivCode { get; set; }

        [JsonPropertyName("updatedBy")]
        public string UpdatedBy { get; set; }
        
        [JsonPropertyName("familyDetails")]
        public List<FamilyDetailDto> FamilyDetails { get; set; } = new();
    }

    public class FamilyDetailDto
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("relation")]
        public string? Relation { get; set; }

        [JsonPropertyName("memberName")]
        public string? MemberName { get; set; }

        [JsonPropertyName("aadhar")]
        public string? Aadhar { get; set; }

        [JsonPropertyName("pan")]
        public string? Pan { get; set; }

        [JsonPropertyName("mobile")]
        public string? Mobile { get; set; }

        [JsonPropertyName("dob")]
        public DateTime? Dob { get; set; }

        [JsonPropertyName("nominee")]
        public string? Nominee { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }
}
