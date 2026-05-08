using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeExperienceRequest
    {
        [JsonPropertyName("EmplId")]
        public string? EmplId { get; set; }
        [JsonPropertyName("DivCode")]
        public int? DivCode { get; set; }
        [JsonPropertyName("UpdatedBy")]
        public string? UpdatedBy { get; set; }

        [JsonPropertyName("ExperienceDetails")]
        public List<ExperienceDetailDto> ExperienceDetails { get; set; } = new();
    }

    public class ExperienceDetailDto
    {
        [JsonPropertyName("Id")]
        public int? Id { get; set; }
        [JsonPropertyName("Company")]
        public string? Company { get; set; }
        [JsonPropertyName("Designation")]
        public string? Designation { get; set; }
        [JsonPropertyName("Description")]
        public string? Description { get; set; }
        [JsonPropertyName("StartDate")]
        public string? StartDate { get; set; }
        [JsonPropertyName("EndDate")]
        public string? EndDate { get; set; }
    }
}
