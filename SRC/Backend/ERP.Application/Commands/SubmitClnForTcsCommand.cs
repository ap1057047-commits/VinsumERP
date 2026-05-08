using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SubmitClnForTcsCommand : IRequest<ClnForTcsSubmitResponse>
    {
        public string ChallanNumbers { get; set; }
        public string Type { get; set; }
        public string CreatedBy { get; set; }

        public SubmitClnForTcsCommand(ClnForTcsSubmitRequest request)
        {
            ChallanNumbers = request.ChallanNumbers;
            Type = request.Type;
            CreatedBy = request.CreatedBy;
        }
    }
}
