using System;

namespace ERP.Application.DTOs
{
    public class ManifestReportDto
    {
        public string Zone { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public string ReportType { get; set; } = string.Empty;

        public int? VehicleCount { get; set; }
        public int? ManifestCount { get; set; }
        public int? DocketCount { get; set; }

        public int? ConsignorConsigneeCount { get; set; }

        public decimal? TotalWeight { get; set; }

        public int? RoadDocketCount { get; set; }
        public decimal? RoadWeight { get; set; }

        public int? AirDocketCount { get; set; }
        public decimal? AirWeight { get; set; }

        public int? TrainDocketCount { get; set; }
        public decimal? TrainWeight { get; set; }

        public int? ExpDocketCount { get; set; }
        public decimal? ExpWeight { get; set; }

        public int? OtherDocketCount { get; set; }
        public decimal? OtherWeight { get; set; }
    }
}