using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GenerateStockReportCommand : IRequest<StockReportResponse>
    {
        public string? FromBranch { get; set; }
        public List<string> ToBranches { get; set; } = new();
        public string? Mode { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 200;
        public bool Export { get; set; } = false;
    }
}
