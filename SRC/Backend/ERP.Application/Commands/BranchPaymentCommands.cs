using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class ApprovePaymentCommand : IRequest<ApproveResponse>
    {
        public string RequestNo { get; set; }
        public string ModifiedBy { get; set; }

        public ApprovePaymentCommand(ApproveRequest request)
        {
            RequestNo = request.RequestNo;
            ModifiedBy = request.ModifiedBy;
        }
    }

    public class RejectPaymentCommand : IRequest<ApproveResponse>
    {
        public string RequestNo { get; set; }
        public string ModifiedBy { get; set; }

        public RejectPaymentCommand(ApproveRequest request)
        {
            RequestNo = request.RequestNo;
            ModifiedBy = request.ModifiedBy;
        }
    }

    public class ExportPaymentReportCommand : IRequest<BranchPaymentExportResponse>
    {
        public string Zone { get; set; }
        public string Branch { get; set; }
        public string From { get; set; }
        public string To { get; set; }

        public ExportPaymentReportCommand(string zone, string branch, string from, string to)
        {
            Zone = zone;
            Branch = branch;
            From = from;
            To = to;
        }
    }
}
