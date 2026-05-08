using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetServiceTypeQuery : IRequest<List<DropdownItemDto>>
    {
        public string ProductCode { get; set; }
    }
}
