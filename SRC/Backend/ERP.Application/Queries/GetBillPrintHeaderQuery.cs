using MediatR;
using ERP.Application.DTOs;

public class GetBillPrintHeaderQuery : IRequest<BillPrintHeaderDto>
{
    public string BillNo { get; set; }
}
