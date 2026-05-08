using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public record UpdateDocketBillingDataCommand(
    List<long> DocketNumbers,  
    string BillBranch,
    string BillCustomerCode,
    string UserCode
) : IRequest<CommonResponse>;
}
