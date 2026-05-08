using MediatR;
using ERP.Application.DTOs;

namespace ERP.Application.Queries
{
    public class GetPrintLoaQuery : IRequest<PrintLoaDto>
    {
        public string LoaNumber { get; set; } = string.Empty;

        public GetPrintLoaQuery(string loaNumber)
        {
            LoaNumber = loaNumber;
        }
    }
}

