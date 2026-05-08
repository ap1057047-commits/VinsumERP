using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Application.Handlers;
using System.Security.Claims;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class Add_1019Controller : ControllerBase
    {
        private readonly GetPendingDocketsQueryHandler _getPendingDocketsHandler;
        private readonly GetDocketDetailsQueryHandler _getDocketDetailsHandler;
        private readonly GetServiceModesQueryHandler _getServiceModesHandler;
        private readonly GetServiceTypesByModeQueryHandler _getServiceTypesHandler;
        private readonly GetTaxDetailsQueryHandler _getTaxDetailsHandler;
        private readonly UpdateFreightCommandHandler _updateFreightHandler;

        public Add_1019Controller(
            GetPendingDocketsQueryHandler getPendingDocketsHandler,
            GetDocketDetailsQueryHandler getDocketDetailsHandler,
            GetServiceModesQueryHandler getServiceModesHandler,
            GetServiceTypesByModeQueryHandler getServiceTypesHandler,
            GetTaxDetailsQueryHandler getTaxDetailsHandler,
            UpdateFreightCommandHandler updateFreightHandler)
        {
            _getPendingDocketsHandler = getPendingDocketsHandler;
            _getDocketDetailsHandler = getDocketDetailsHandler;
            _getServiceModesHandler = getServiceModesHandler;
            _getServiceTypesHandler = getServiceTypesHandler;
            _getTaxDetailsHandler = getTaxDetailsHandler;
            _updateFreightHandler = updateFreightHandler;
        }

        /// <summary>
        /// Get pending dockets for a branch (Maps to: Page_Load -> notupdated())
        /// </summary>
        /// <param name="branchCode">Branch code from session</param>
        /// <returns>List of pending dockets</returns>
        [HttpGet("pending")]
        [ProducesResponseType(typeof(ApiResponseDto<List<PendingDocketDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPendingDockets([FromQuery] string branchCode)
        {
            if (string.IsNullOrWhiteSpace(branchCode))
            {
                return BadRequest(new ApiResponseDto<List<PendingDocketDto>>
                {
                    Success = false,
                    Message = "Branch code is required."
                });
            }

            var query = new GetPendingDocketsQuery { BranchCode = branchCode };
            var result = await _getPendingDocketsHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Search for docket details (Maps to: btnSearch_Click)
        /// </summary>
        /// <param name="request">Docket search request</param>
        /// <returns>Docket details with charges</returns>
        [HttpPost("search")]
        [ProducesResponseType(typeof(ApiResponseDto<DocketDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SearchDocket([FromBody] DocketSearchRequestDto request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponseDto<DocketDetailsDto>
                {
                    Success = false,
                    Message = "Invalid request."
                });
            }

            var query = new GetDocketDetailsQuery
            {
                DocketNo = request.DocketNo,
                BranchCode = request.BranchCode
            };

            var result = await _getDocketDetailsHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all service modes (Maps to: ddlmodes())
        /// </summary>
        /// <returns>List of service modes</returns>
        [HttpGet("service-modes")]
        [ProducesResponseType(typeof(ApiResponseDto<List<ServiceModeDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServiceModes()
        {
            var query = new GetServiceModesQuery();
            var result = await _getServiceModesHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get service types by mode (Maps to: ddlmode_TextChanged -> ddlmodelist(string mode))
        /// </summary>
        /// <param name="mode">Service mode code</param>
        /// <returns>List of service types</returns>
        [HttpGet("service-types/{mode}")]
        [ProducesResponseType(typeof(ApiResponseDto<List<ServiceTypeDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetServiceTypes(string mode)
        {
            if (string.IsNullOrWhiteSpace(mode))
            {
                return BadRequest(new ApiResponseDto<List<ServiceTypeDto>>
                {
                    Success = false,
                    Message = "Mode is required."
                });
            }

            var query = new GetServiceTypesByModeQuery { Mode = mode };
            var result = await _getServiceTypesHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get tax details based on parameters (Maps to: fillTax())
        /// </summary>
        /// <param name="request">Tax request parameters</param>
        /// <returns>List of applicable taxes</returns>
        [HttpPost("tax-details")]
        [ProducesResponseType(typeof(ApiResponseDto<List<TaxDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTaxDetails([FromBody] TaxRequestDto request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponseDto<List<TaxDto>>
                {
                    Success = false,
                    Message = "Invalid request."
                });
            }

            var query = new GetTaxDetailsQuery
            {
                Mode = request.Mode,
                Basis = request.Basis,
                Origin = request.Origin,
                Destination = request.Destination,
                CustomerGSTIN = request.CustomerGSTIN,
                FromState = request.FromState,
                ToState = request.ToState,
                CustState = request.CustState
            };

            var result = await _getTaxDetailsHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Update freight for a docket (Maps to: btnFreightUpdate_Click + freightcal())
        /// </summary>
        /// <param name="request">Freight update request</param>
        /// <returns>Success message</returns>
        [HttpPost("update-freight")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateFreight([FromBody] FreightUpdateRequestDto request)
        {
            if (request == null)
            {
                return BadRequest(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "Invalid request."
                });
            }

            // Get user code from JWT token claims
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                          ?? User.FindFirst("UserCode")?.Value
                          ?? User.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrWhiteSpace(userCode))
            {
                return Unauthorized(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "User code not found in token."
                });
            }

            var command = new UpdateFreightCommand
            {
                DocketNo = request.DocketNo,
                Date = request.Date,
                Mode = request.Mode,
                ServiceType = request.ServiceType,
                ChargeableWeight = request.ChargeableWeight,
                Rate = request.Rate,
                Tax = request.Tax,
                DwbId = request.DwbId,
                Charges = request.Charges,
                UserCode = userCode
            };

            var result = await _updateFreightHandler.Handle(command);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}