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
    public class BranchRequirementController : ControllerBase
    {
        private readonly GetBranchInfoQueryHandler _getBranchInfoHandler;
        private readonly GetZoneInfoQueryHandler _getZoneInfoHandler;
        private readonly GetRequirementMasterQueryHandler _getRequirementMasterHandler;
        private readonly GetBranchRequirementsQueryHandler _getBranchRequirementsHandler;
        private readonly GetZonalHeadEmailQueryHandler _getZonalHeadEmailHandler;
        private readonly CheckUserLevelQueryHandler _checkUserLevelHandler;
        private readonly SaveBranchRequirementCommandHandler _saveBranchRequirementHandler;
        private readonly SendRequirementEmailCommandHandler _sendEmailHandler;
        private readonly IWebHostEnvironment _environment;

        public BranchRequirementController(
            GetBranchInfoQueryHandler getBranchInfoHandler,
            GetZoneInfoQueryHandler getZoneInfoHandler,
            GetRequirementMasterQueryHandler getRequirementMasterHandler,
            GetBranchRequirementsQueryHandler getBranchRequirementsHandler,
            GetZonalHeadEmailQueryHandler getZonalHeadEmailHandler,
            CheckUserLevelQueryHandler checkUserLevelHandler,
            SaveBranchRequirementCommandHandler saveBranchRequirementHandler,
            SendRequirementEmailCommandHandler sendEmailHandler,
            IWebHostEnvironment environment)
        {
            _getBranchInfoHandler = getBranchInfoHandler;
            _getZoneInfoHandler = getZoneInfoHandler;
            _getRequirementMasterHandler = getRequirementMasterHandler;
            _getBranchRequirementsHandler = getBranchRequirementsHandler;
            _getZonalHeadEmailHandler = getZonalHeadEmailHandler;
            _checkUserLevelHandler = checkUserLevelHandler;
            _saveBranchRequirementHandler = saveBranchRequirementHandler;
            _sendEmailHandler = sendEmailHandler;
            _environment = environment;
        }

        /// <summary>
        /// Get branch information (Maps to: GetBranch())
        /// </summary>
        [HttpGet("branch/{branchCode}")]
        [ProducesResponseType(typeof(ApiResponseDto<BranchInfoDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBranchInfo(string branchCode)
        {
            var query = new GetBranchInfoQuery { BranchCode = branchCode };
            var result = await _getBranchInfoHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get zone information (Maps to: GetZone())
        /// </summary>
        [HttpGet("zone/{branchCode}")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetZoneInfo(string branchCode)
        {
            var query = new GetZoneInfoQuery { BranchCode = branchCode };
            var result = await _getZoneInfoHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all requirements (Maps to: GetRequirementData())
        /// </summary>
        [HttpGet("requirements")]
        [ProducesResponseType(typeof(ApiResponseDto<List<RequirementMasterDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRequirements()
        {
            var query = new GetRequirementMasterQuery();
            var result = await _getRequirementMasterHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get branch requirements grid data (Maps to: FillGrid())
        /// </summary>
        [HttpGet("branch-requirements/{branchCode}")]
        [ProducesResponseType(typeof(ApiResponseDto<List<BranchRequirementGridDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBranchRequirements(string branchCode, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var query = new GetBranchRequirementsQuery
            {
                BranchCode = branchCode,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _getBranchRequirementsHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Check user level (Maps to: CheckUserLevel())
        /// </summary>
        [HttpGet("user-level/{userId}")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CheckUserLevel(int userId)
        {
            var query = new CheckUserLevelQuery { UserId = userId };
            var result = await _checkUserLevelHandler.Handle(query);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }


        /// <summary>
        /// Save branch requirement (Maps to: btnSave_Click)
        /// </summary>
        [HttpPost("save")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SaveBranchRequirement([FromBody] BranchRequirementDto request)
        {
            try
            {
                // Get user info from JWT token
                var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("UserCode")?.Value;
                var userName = User.FindFirst(ClaimTypes.Name)?.Value
                              ?? User.FindFirst("UserName")?.Value;

                if (string.IsNullOrWhiteSpace(userCode))
                {
                    return Unauthorized(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "User code not found in token."
                    });
                }

                var command = new SaveBranchRequirementCommand
                {
                    RequestDate = request.RequestDate,
                    Branch = request.Branch,
                    Zone = request.Zone,
                    RequestRaisedBy = userCode,
                    RequirementId = request.RequirementId,
                    Quantity = request.Quantity,
                    TAT = request.TAT,
                    ReasonOfRequirement = request.ReasonOfRequirement,
                    LastServiceAndPurchase = request.LastServiceAndPurchase,
                    Quotation1 = request.Quotation1,
                    Quotation2 = request.Quotation2,
                    Quotation3 = request.Quotation3,
                    BranchQuotationFile1 = request.BranchQuotationFile1?.FileName,
                    BranchQuotationFile2 = request.BranchQuotationFile2?.FileName,
                    BranchQuotationFile3 = request.BranchQuotationFile3?.FileName,
                    Remarks = request.Remarks,
                    UserCode = userCode
                };

                var result = await _saveBranchRequirementHandler.Handle(command);

                if (result.Success && result.Data == "Success")
                {
                    // Send email notification
                    var requirementName = await GetRequirementNameById(request.RequirementId);
                    var emailCommand = new SendRequirementEmailCommand
                    {
                        Requirement = requirementName,
                        ReasonRequirement = request.ReasonOfRequirement,
                        Branch = request.Branch,
                        Zone = request.Zone,
                        RequestRaisedBy = $"{userName} ({userCode})",
                        BranchCode = request.Branch.Split('-')[0].Trim()
                    };

                    await _sendEmailHandler.Handle(emailCommand);
                }

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Save branch requirement with file uploads (alternative endpoint using multipart/form-data)
        /// </summary>
        [HttpPost("save-with-files")]
        [ProducesResponseType(typeof(ApiResponseDto<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SaveBranchRequirementWithFiles([FromForm] BranchRequirementDto request)
        {
            try
            {
                // Get user info from JWT token
                var userCode = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                              ?? User.FindFirst("UserCode")?.Value;
                var userName = User.FindFirst(ClaimTypes.Name)?.Value
                              ?? User.FindFirst("UserName")?.Value;
                var branchCode = User.FindFirst("BranchCode")?.Value;

                if (string.IsNullOrWhiteSpace(userCode))
                {
                    return Unauthorized(new ApiResponseDto<string>
                    {
                        Success = false,
                        Message = "User code not found in token."
                    });
                }

                // Upload files
                string fileName1 = null;
                string fileName2 = null;
                string fileName3 = null;

                if (request.BranchQuotationFile1 != null)
                {
                    var uploadResult1 = await UploadFile(request.BranchQuotationFile1);
                    if (!uploadResult1.Success)
                    {
                        return BadRequest(new ApiResponseDto<string>
                        {
                            Success = false,
                            Message = uploadResult1.Message
                        });
                    }
                    fileName1 = uploadResult1.FileName;
                }

                if (request.BranchQuotationFile2 != null)
                {
                    var uploadResult2 = await UploadFile(request.BranchQuotationFile2);
                    if (uploadResult2.Success)
                    {
                        fileName2 = uploadResult2.FileName;
                    }
                }

                if (request.BranchQuotationFile3 != null)
                {
                    var uploadResult3 = await UploadFile(request.BranchQuotationFile3);
                    if (uploadResult3.Success)
                    {
                        fileName3 = uploadResult3.FileName;
                    }
                }

                var command = new SaveBranchRequirementCommand
                {
                    RequestDate = request.RequestDate,
                    Branch = request.Branch,
                    Zone = request.Zone,
                    RequestRaisedBy = userCode,
                    RequirementId = request.RequirementId,
                    Quantity = request.Quantity,
                    TAT = request.TAT,
                    ReasonOfRequirement = request.ReasonOfRequirement,
                    LastServiceAndPurchase = request.LastServiceAndPurchase,
                    Quotation1 = request.Quotation1,
                    Quotation2 = request.Quotation2,
                    Quotation3 = request.Quotation3,
                    BranchQuotationFile1 = fileName1,
                    BranchQuotationFile2 = fileName2,
                    BranchQuotationFile3 = fileName3,
                    Remarks = request.Remarks,
                    UserCode = userCode
                };

                var result = await _saveBranchRequirementHandler.Handle(command);

                if (result.Success && result.Data == "Success")
                {
                    // Send email notification
                    var requirementName = await GetRequirementNameById(request.RequirementId);
                    var emailCommand = new SendRequirementEmailCommand
                    {
                        Requirement = requirementName,
                        ReasonRequirement = request.ReasonOfRequirement,
                        Branch = request.Branch,
                        Zone = request.Zone,
                        RequestRaisedBy = $"{userName} ({userCode})",
                        BranchCode = branchCode ?? request.Branch.Split('-')[0].Trim()
                    };

                    await _sendEmailHandler.Handle(emailCommand);
                }

                if (!result.Success)
                {
                    return BadRequest(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponseDto<string>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                });
            }
        }

        private async Task<FileUploadResponseDto> UploadFile(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return new FileUploadResponseDto
                    {
                        Success = false,
                        Message = "No file provided."
                    };
                }

                // Validate file extension
                var fileExtension = Path.GetExtension(file.FileName).ToLower();
                var allowedExtensions = new List<string> { ".pdf", ".jpeg", ".jpg", ".png" };

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return new FileUploadResponseDto
                    {
                        Success = false,
                        Message = "Only PDF, JPEG, and PNG files are allowed!"
                    };
                }

                // Create upload directory
                var uploadPath = Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, "Uploads", "AdminModule", "LocalQuotation");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var filePath = Path.Combine(uploadPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return new FileUploadResponseDto
                {
                    Success = true,
                    Message = "File uploaded successfully!",
                    FileName = fileName
                };
            }
            catch (Exception ex)
            {
                return new FileUploadResponseDto
                {
                    Success = false,
                    Message = $"Error uploading file: {ex.Message}"
                };
            }
        }

        private async Task<string> GetRequirementNameById(int requirementId)
        {
            var query = new GetRequirementMasterQuery();
            var result = await _getRequirementMasterHandler.Handle(query);

            if (result.Success && result.Data != null)
            {
                var requirement = result.Data.FirstOrDefault(r => r.RequirementId == requirementId);
                return requirement?.Requirement ?? string.Empty;
            }

            return string.Empty;
        }
    }
}