using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetVehiclesQuery : IRequest<List<VehicleOption>>
    {
    }

    public class GetForemenQuery : IRequest<List<ForemanOption>>
    {
    }

    public class GetDriverByDLQuery : IRequest<Dictionary<string, object>?>
    {
        public string? DLNo { get; set; }
        public string? Dob { get; set; }
    }

    public class GetDriverListQuery : IRequest<List<Dictionary<string, object>>>
    {
    }
}
