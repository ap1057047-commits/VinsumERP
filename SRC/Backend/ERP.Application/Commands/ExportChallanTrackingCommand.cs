using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class ExportChallanTrackingCommand : IRequest<ChallanTrackingExportResponse>
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }

        public ExportChallanTrackingCommand(string fromDate, string toDate)
        {
            FromDate = fromDate;
            ToDate = toDate;
        }
    }
}
