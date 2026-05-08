using System;
using System.Collections.Generic;

namespace ERP.Application.DTOs.LocalChallan
{
    public class CreateLocalChallanRequest
    {
        public string FromBranch { get; set; } = string.Empty;
        public string ToBranch { get; set; } = string.Empty;
        public string VehicleNo { get; set; } = string.Empty;
        public string UserCode { get; set; } = string.Empty;
        public DateTime ManifestDate { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public decimal OpeningKm { get; set; }

        public List<LocalChallanDocketDto> Dockets { get; set; } = new();
    }
}
