using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SubmitPackagingWareHouseInCommand : IRequest<PackagingWareHouseInSubmitResponse>
    {
        public List<PackagingWareHouseInGRNEntry> Entries { get; set; }

        public SubmitPackagingWareHouseInCommand(List<PackagingWareHouseInGRNEntry> entries)
        {
            Entries = entries;
        }
    }
}
