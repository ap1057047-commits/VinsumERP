using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries.BookingRegister
{
    public class GetSubtypeListQuery : IRequest<List<string>>
    {
        public string selectionText { get; set; }
    }
}
