using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries
{
    public class GetMacAddressQueries : IRequest<MacAddressDetails>
    {
        public string MacAddress { get; }

        public GetMacAddressQueries(string macAddress)
        {
            MacAddress = macAddress;
        }
    }
}
