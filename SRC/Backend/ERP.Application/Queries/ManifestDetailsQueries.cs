using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public record GetManifestDetailsQuery(string ChallanId) : IRequest<List<ManifestDetail>>; 

}
