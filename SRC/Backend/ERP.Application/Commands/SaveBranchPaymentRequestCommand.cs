using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveBranchPaymentRequestCommand : IRequest<BranchPaymentSaveResponse>
    {
        public List<PaymentRow> Items { get; set; }
        public string CreatedBy { get; set; }

        public SaveBranchPaymentRequestCommand(BranchPaymentSaveRequest request)
        {
            Items = request.Items;
            CreatedBy = request.CreatedBy;
        }
    }
}
