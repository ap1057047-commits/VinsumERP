using ERP.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/customer-rate-master")]
    public class CustomerRateMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerRateMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("customers/{branch}")]
        public async Task<IActionResult> GetCustomers(string branch)
        {
            var data = await _mediator.Send(
                new GetCustomersByBranchQuery
                {
                    Branch = branch
                });

            return Ok(data);
        }

        [HttpGet("contracts/{customerCode}")]
        public async Task<IActionResult> GetContracts(string customerCode)
        {
            var data = await _mediator.Send(
                new GetContractsQuery(customerCode));

            return Ok(data);
        }


        [HttpGet("rates/{customerCode}")]
        public async Task<IActionResult> GetRates(string customerCode)
        {
            var data = await _mediator.Send(
                new GetCustomerContractRatesQuery(customerCode));

            return Ok(data);
        }

        [HttpGet("download/{customerCode}/{contractNo}")]
        public async Task<IActionResult> DownloadContract(
            string customerCode,
            string contractNo)
        {
            var fileBytes = await _mediator.Send(
                new DownloadCustomerContractQuery(
                    customerCode,
                    contractNo));

            string filename = $"{customerCode}_{contractNo}.pdf";

            return File(fileBytes,
                        "application/octet-stream",
                        filename);
        }

        [HttpDelete("{customerCode}/{contractNo}/{userCode}")]
        public async Task<IActionResult> DeleteAgreement(
            string customerCode,
            string contractNo,
            string userCode)
        {
            bool result = await _mediator.Send(
                new DeleteCustomerContractFileQuery(
                    customerCode,
                    contractNo,
                    userCode));

            return Ok(result);
        }
    }
}
