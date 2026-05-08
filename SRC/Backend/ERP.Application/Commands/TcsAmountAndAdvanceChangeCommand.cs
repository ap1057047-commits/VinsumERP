using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class TcsAmountAndAdvanceChangeCommand : IRequest<CommonResponse>
    {
        public string TCSNo { get; set; }
        public decimal? NewTotal { get; set; }
        public decimal? NewAdvance { get; set; }
        public string UserCode { get; set; }
    }
}
