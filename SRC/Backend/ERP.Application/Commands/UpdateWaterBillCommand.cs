using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands;

public class UpdateWaterBillCommand : IRequest<CommandResult>
{
    public int Id { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string UTRDetails { get; set; }
}

