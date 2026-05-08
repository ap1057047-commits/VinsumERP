using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Commands
{
    public class SaveSubLedgerCommand : IRequest<SubLedgerSaveResponse>
    {
        public SubLedgerSaveRequest Request { get; set; }
    }
}
