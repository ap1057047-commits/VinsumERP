using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SubmitPackagingTransferInCommand : IRequest<PackagingTransferInSubmitResponse>
    {
        public List<PackagingTransferInGRNEntry> Entries { get; set; }

        public SubmitPackagingTransferInCommand(List<PackagingTransferInGRNEntry> entries)
        {
            Entries = entries;
        }
    }
}
