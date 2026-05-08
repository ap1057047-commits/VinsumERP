using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class GenerateBookingReportCommand : IRequest<BookingReportResponse>
    {
        public List<string> Zones { get; set; } = new();
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public BookingFilterType FilterType { get; set; } = BookingFilterType.ALL;
        public string Customer { get; set; } = string.Empty;
        public List<string> Branches { get; set; } = new();
        public string SubType { get; set; } = "ALL";
        public BookingUserType UserType { get; set; } = BookingUserType.CRPRT;
        public string UserBranch { get; set; } = string.Empty;
        public bool ExportToExcel { get; set; } = true;
    }
}