using ERP.Application.DTOs;
using MediatR;
using System.Collections.Generic;

namespace ERP.Application.Queries
{
    public class GetBookingSlaGrid : IRequest<List<BookingSlaGridDto>>
    {
        public string Branch { get; set; }
    }
}
