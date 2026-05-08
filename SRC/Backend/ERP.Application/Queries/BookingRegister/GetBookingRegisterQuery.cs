using MediatR;
using System.Data;

namespace ERP.Application.Queries.BookingRegister
{
    public class GetBookingRegisterQuery : IRequest<DataTable>
    {
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public string selectionColumn { get; set; }  // e.g. PRODUCT_CODE
		public string selectionValue { get; set; }   // e.g. ROAD
        public string reportType { get; set; } // SHOW | EXCEL
    }
}
