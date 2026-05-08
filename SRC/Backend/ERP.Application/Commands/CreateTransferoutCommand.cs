using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class CreateTransferoutCommand : IRequest<int>
    {
        public int FromCustomerCode { get; set; }
        public int ToCustomerCode { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public DateOnly OnDate { get; set; }
        public string LrNo { get; set; } = string.Empty;
        public string TransporterName { get; set; } = string.Empty;
        public string RefPoNo { get; set; } = string.Empty;
        public DateOnly TransferOutDate { get; set; }

        public List<TransferoutDetailCommandDto> Details { get; set; } = new List<TransferoutDetailCommandDto>();
    }
}