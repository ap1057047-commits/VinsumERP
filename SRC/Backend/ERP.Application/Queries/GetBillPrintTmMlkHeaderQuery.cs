using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBillPrintTmMlkHeaderQuery : IRequest<BillPrintTmMlkHeaderDto>
    {
        public string BillNo { get; set; }
    }
}
