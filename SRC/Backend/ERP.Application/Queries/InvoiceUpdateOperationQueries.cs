using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record InvoiceUpdateOperationQueries(DocketDetailsRequest request) : IRequest<List<DocketDetailsForInvUpdateResponse>>;
     
}
