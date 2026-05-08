using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class MacAddressCommand : IRequest<CommonResponse>
    {
        public string MacAddress { get; set; }

        public string MacDescription {  get; set; }

        public string MacStatus {  get; set; }  

    }


    public class MacAddressUpdateCommand : IRequest<CommonResponse>
    {
        public string MacAddress { get; set; }

        public string MacDescription { get; set; }

        public string MacStatus { get; set; }

    }
}
