using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public record ExportLedgerCCWCommand(LedgerCCWRequest Request) : IRequest<byte[]>;
}
