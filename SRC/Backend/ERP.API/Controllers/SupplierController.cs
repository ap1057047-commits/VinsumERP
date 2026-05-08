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
    public class SupplierController : ControllerBase
    {
        private readonly GetAllServiceMastersQueryHandler _getAllServiceMastersHandler;
        private readonly GetSupplierByIdQueryHandler _getSupplierByIdHandler;
        private readonly GetSupplierListQueryHandler _getSupplierListHandler;
        private readonly GetSupplierServicesQueryHandler _getSupplierServicesHandler;
        private readonly CreateSupplierCommandHandler _createSupplierHandler;
        private readonly UpdateSupplierCommandHandler _updateSupplierHandler;
        private readonly ApproveSupplierCommandHandler _approveSupplierHandler;
        private readonly BlacklistSupplierCommandHandler _blacklistSupplierHandler;

        public SupplierController(
            GetAllServiceMastersQueryHandler getAllServiceMastersHandler,
            GetSupplierByIdQueryHandler getSupplierByIdHandler,
            GetSupplierListQueryHandler getSupplierListHandler,
            GetSupplierServicesQueryHandler getSupplierServicesHandler,
            CreateSupplierCommandHandler createSupplierHandler,
            UpdateSupplierCommandHandler updateSupplierHandler,
            ApproveSupplierCommandHandler approveSupplierHandler,
            BlacklistSupplierCommandHandler blacklistSupplierHandler)
        {
            _getAllServiceMastersHandler = getAllServiceMastersHandler;
            _getSupplierByIdHandler = getSupplierByIdHandler;
            _getSupplierListHandler = getSupplierListHandler;
            _getSupplierServicesHandler = getSupplierServicesHandler;
            _createSupplierHandler = createSupplierHandler;
            _updateSupplierHandler = updateSupplierHandler;
            _approveSupplierHandler = approveSupplierHandler;
            _blacklistSupplierHandler = blacklistSupplierHandler;
        }

        /// <summary>
        /// Get all service types for supplier selection
        /// </summary>
        [HttpGet("service-types")]
        [ProducesResponseType(typeof(ApiResponseDto<List<ServiceMasterDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetServiceTypes()
        {
            var query = new GetAllServiceMastersQuery();
            var result = await _getAllServiceMastersHandler.Handle(query);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get supplier by ID
        /// </summary>
        [HttpGet("{divCode}/{panNo}/{branchCode}/{supplierCode}")]
        [ProducesResponseType(typeof(ApiResponseDto<SupplierMasterDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupplierById(int divCode, string panNo, string branchCode, string supplierCode)
        {
            var query = new GetSupplierByIdQuery
            {
                DivCode = divCode,
                PanNo = panNo,
                BranchCode = branchCode,
                SupplierCode = supplierCode
            };
            var result = await _getSupplierByIdHandler.Handle(query);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get supplier list with filters
        /// </summary>
        [HttpGet("list")]
        [ProducesResponseType(typeof(ApiResponseDto<List<SupplierListDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupplierList(
            [FromQuery] string supplierCode = null,
            [FromQuery] string supplierName = null,
            [FromQuery] string panNo = null,
            [FromQuery] string branchCode = null,
            [FromQuery] string status = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = new GetSupplierListQuery
            {
                SupplierCode = supplierCode,
                SupplierName = supplierName,
                PanNo = panNo,
                BranchCode = branchCode,
                Status = status,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            var result = await _getSupplierListHandler.Handle(query);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Get supplier services
        /// </summary>
        [HttpGet("{divCode}/{branchCode}/{supplierCode}/services")]
        [ProducesResponseType(typeof(ApiResponseDto<List<SupplierServiceDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSupplierServices(int divCode, string branchCode, string supplierCode)
        {
            var query = new GetSupplierServicesQuery
            {
                DivCode = divCode,
                BranchCode = branchCode,
                SupplierCode = supplierCode
            };
            var result = await _getSupplierServicesHandler.Handle(query);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Create new supplier
        /// </summary>
        [HttpPost("create")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateSupplier([FromBody] CreateSupplierRequestDto request)
        {
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("UserCode")?.Value;
            var branchCode = User.FindFirst("BranchCode")?.Value;

            if (string.IsNullOrWhiteSpace(userCode))
            {
                return Unauthorized(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "User code not found in token."
                });
            }

            var command = new CreateSupplierCommand
            {
                SupplierMaster = request.SupplierMaster,
                SupplierServices = request.SupplierServices,
                UserCode = userCode,
                BranchCode = branchCode ?? request.SupplierMaster.BranchCode
            };

            var result = await _createSupplierHandler.Handle(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Update existing supplier
        /// </summary>
        [HttpPut("update")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSupplier([FromBody] UpdateSupplierRequestDto request)
        {
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("UserCode")?.Value;
            var branchCode = User.FindFirst("BranchCode")?.Value;

            if (string.IsNullOrWhiteSpace(userCode))
            {
                return Unauthorized(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "User code not found in token."
                });
            }

            var command = new UpdateSupplierCommand
            {
                SupplierMaster = request.SupplierMaster,
                SupplierServices = request.SupplierServices,
                UserCode = userCode,
                BranchCode = branchCode ?? request.SupplierMaster.BranchCode
            };

            var result = await _updateSupplierHandler.Handle(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Approve supplier
        /// </summary>
        [HttpPost("approve")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ApproveSupplier([FromBody] ApproveSupplierCommand command)
        {
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("UserCode")?.Value;

            if (string.IsNullOrWhiteSpace(userCode))
            {
                return Unauthorized(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "User code not found in token."
                });
            }

            command.ApprovedUser = userCode;
            var result = await _approveSupplierHandler.Handle(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// Blacklist supplier
        /// </summary>
        [HttpPost("blacklist")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> BlacklistSupplier([FromBody] BlacklistSupplierCommand command)
        {
            var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("UserCode")?.Value;

            if (string.IsNullOrWhiteSpace(userCode))
            {
                return Unauthorized(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = "User code not found in token."
                });
            }

            command.UserCode = userCode;
            var result = await _blacklistSupplierHandler.Handle(command);
            return result.Success ? Ok(result) : BadRequest(result);
        }
    }
}