using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries.BookingRegister
{
    public class BookingRegisterSearchCustomersQuery : IRequest<List<string>>
    {
        public string prefixText { get; set; }
        public int count { get; set; }
    }
}
