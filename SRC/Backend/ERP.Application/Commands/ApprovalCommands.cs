using MediatR;

namespace ERP.Application.Commands
{
    public class ApproveCommand : IRequest<bool>
    {
        public string AppNo { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class RejectCommand : IRequest<bool>
    {
        public string AppNo { get; set; }
        public string ModifiedBy { get; set; }
    }
}
