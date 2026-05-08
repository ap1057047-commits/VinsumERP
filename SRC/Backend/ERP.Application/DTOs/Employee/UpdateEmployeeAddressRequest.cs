using System;
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeAddressRequest
    {
        [JsonPropertyName("emplId")]
        public string EmplId { get; set; }

        [JsonPropertyName("divCode")]
        public int? DivCode { get; set; }

        [JsonPropertyName("updatedBy")]
        public string UpdatedBy { get; set; }

        // Current Address
        [JsonPropertyName("cAddress")]
        public string? CAddress { get; set; }

        [JsonPropertyName("cState")]
        public string? CState { get; set; }

        [JsonPropertyName("cCity")]
        public string? CCity { get; set; }

        [JsonPropertyName("cPincode")]
        public decimal? CPincode { get; set; }

        // Permanent Address
        [JsonPropertyName("pAddress")]
        public string? PAddress { get; set; }

        [JsonPropertyName("pState")]
        public string? PState { get; set; }

        [JsonPropertyName("pCity")]
        public string? PCity { get; set; }

        [JsonPropertyName("pPincode")]
        public decimal? PPincode { get; set; }
    }
}
