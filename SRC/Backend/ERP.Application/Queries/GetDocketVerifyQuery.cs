using MediatR;

namespace ERP.Application.Queries
{

    public class GetDocketVerifyQuery : IRequest<bool>
    {
        public string DocketNumber { get; set; }

        public string BranchCode { get; set; }
    }


    public class VerifyResultDto
    {
        public int DocketCount { get; set; }
    }
}