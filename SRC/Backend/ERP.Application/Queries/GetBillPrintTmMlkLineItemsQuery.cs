using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetBillPrintTmMlkLineItemsQuery
        : IRequest<List<BillPrintTmMlkLineItemDto>>
    {
        public string BillNo { get; set; }
    }
}
