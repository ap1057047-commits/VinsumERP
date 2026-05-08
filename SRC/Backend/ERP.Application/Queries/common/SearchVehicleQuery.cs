using MediatR;
using System.Collections.Generic;
using ERP.Application.DTOs.Common;

namespace ERP.Application.Queries.Common
{
    public record SearchVehicleQuery(string Prefix)
        : IRequest<List<VehicleDto>>;
}
