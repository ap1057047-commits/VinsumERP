using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GenerateDeliveryReportCommand : IRequest<DeliveryReportResponse>
    {
        public List<string> Zones { get; set; } = new();
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public FilterType FilterType { get; set; } = FilterType.ALL;
        public string Customer { get; set; } = string.Empty;
        public List<string> Branches { get; set; } = new();
        public string SubType { get; set; } = "ALL";
        public UserType UserType { get; set; } = UserType.CRPRT;
        public string UserBranch { get; set; } = string.Empty;
        public bool ExportToExcel { get; set; } = true;
    }

    public class DeliveryReportResponse
    {
        public List<DeliveryReportItem> Data { get; set; } = new();
        public byte[]? ExcelData { get; set; }
        public bool NoData { get; set; }
        public string? Error { get; set; }
    }
}