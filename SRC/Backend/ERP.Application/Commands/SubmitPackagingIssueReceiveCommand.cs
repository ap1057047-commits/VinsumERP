using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SubmitPackagingIssueReceiveCommand : IRequest<PackagingIssueReceiveSubmitResponse>
    {
        public string Dwbno { get; set; }
        public string ReceivedBy { get; set; }

        public SubmitPackagingIssueReceiveCommand(PackagingIssueReceiveSubmitRequest request)
        {
            Dwbno = request.Dwbno;
            ReceivedBy = request.ReceivedBy;
        }
    }
}
