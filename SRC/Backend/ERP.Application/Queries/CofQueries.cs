using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetCofEntryQuery : IRequest<CofEntryResponse>
    {
        public string? CofNo { get; set; }
    }
}
