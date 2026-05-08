using MediatR;
using ERP.Application.Commands;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using ERP.Infrastructure.Data;
using ERP.Infrastructure;
using ERP.Domain.Entities.Current;

namespace ERP.Application.Handlers
{
    public class CreateTransferoutCommandHandler : IRequestHandler<CreateTransferoutCommand, int>
    {
        private readonly ERPContext _context;

        public CreateTransferoutCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateTransferoutCommand command, CancellationToken cancellationToken)
        {
            if (command.FromCustomerCode <= 0)
                throw new ValidationException("Please Select From Customer.");
            if (command.ToCustomerCode <= 0)
                throw new ValidationException("Please Select To Customer.");
            if (string.IsNullOrWhiteSpace(command.InvoiceNo))
                throw new ValidationException("Please Enter InvoiceNO.");
            if (string.IsNullOrWhiteSpace(command.LrNo))
                throw new ValidationException("Please Enter LrNo.");
            if (string.IsNullOrWhiteSpace(command.TransporterName))
                throw new ValidationException("Please Enter TransportName.");
            if (string.IsNullOrWhiteSpace(command.RefPoNo))
                throw new ValidationException("Please Enter Ref P/O No.");
            if (command.Details == null || command.Details.Count == 0)
                throw new ValidationException("Please Enter at least one Part Detail.");

            if (!command.Details.Any(d => !string.IsNullOrWhiteSpace(d.FlowId)))
                throw new ValidationException("Please Enter at least one Part Detail with a Flow ID.");


            using (var transaction = await _context.Database.BeginTransactionAsync(cancellationToken))
            {
                try
                {
                    // 2a. Insert Header
                    var header = new TransferoutHeader
                    {
                        FromCustomer = command.FromCustomerCode,
                        ToCustomer = command.ToCustomerCode,
                        InvoiceNo = command.InvoiceNo,
                        OnDate = command.OnDate,
                        LrNo = command.LrNo,
                        TransporterName = command.TransporterName,
                        RefPoNo = command.RefPoNo,
                        TransferOutDate = command.TransferOutDate,
                        CreatedOn = DateTime.Now // SETDATE() in SQL
                    };

                    _context.TransferoutHeaders.Add(header);
                    await _context.SaveChangesAsync(cancellationToken);

                    int requestNo = header.RequestNo;

                    foreach (var detailDto in command.Details)
                    {
                        if (string.IsNullOrWhiteSpace(detailDto.FlowId)) continue;
                        string partName = detailDto.PartName.Split('>')[0].Trim();

                        var detail = new TransferoutDetail
                        {
                            RequestNo = requestNo,
                            PartName = partName,
                            FlowId = detailDto.FlowId,
                            Qty = detailDto.Quantity
                        };
                        _context.TransferoutDetails.Add(detail);
                    }

                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    return requestNo;
                }
                catch
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw; 
                }
            }
        }
    }
}