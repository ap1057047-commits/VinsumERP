using MediatR;
using ERP.Application.DTOs;

public class SaveBillFlowActionsCommand : IRequest<string>
{
    public BillFlowActionUpdateRequestDto Request { get; set; }
}
