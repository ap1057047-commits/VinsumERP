using MediatR;

namespace ERP.Application.Commands;

public record UpdateCCPPONumberCommand(string InvoiceNo, string PoNumber) : IRequest<bool>;

