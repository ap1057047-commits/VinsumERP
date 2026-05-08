using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands;

public record DeleteDocketCommand(string DocketNo, string? DeletedBy, string? Reason)
    : IRequest<DocketDeleteCommandResult>;








