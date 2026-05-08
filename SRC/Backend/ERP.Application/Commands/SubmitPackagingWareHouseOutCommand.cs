using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SubmitPackagingWareHouseOutCommand : IRequest<PackagingWareHouseOutSubmitResponse>
    {
        public string FromCustomer { get; set; }
        public string ToCustomer { get; set; }
        public string ChallanNo { get; set; }
        public string OutDate { get; set; }
        public List<PartEntry> Parts { get; set; }

        public SubmitPackagingWareHouseOutCommand(PackagingWareHouseOutSubmitRequest request)
        {
            FromCustomer = request.FromCustomer;
            ToCustomer = request.ToCustomer;
            ChallanNo = request.ChallanNo;
            OutDate = request.OutDate;
            Parts = request.Parts;
        }
    }
}
