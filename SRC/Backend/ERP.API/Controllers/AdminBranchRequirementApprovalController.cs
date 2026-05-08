using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AdminBranchRequirementApprovalController : ControllerBase
    {
        [HttpGet("requirements")]
        public IActionResult GetBranchRequirements([FromQuery] string requestStatus = "")
        {
            return Ok(new
            {
                totalRequests = 15,
                data = new[]
                {
                    new
                    {
                        requestId = 1,
                        requestDate = "2025-01-15",
                        branchCode = "BRN001",
                        zone = "North",
                        requirement = "Office Supplies",
                        status = "PENDING"
                    }
                }
            });
        }

        [HttpGet("requirements/{requestId}")]
        public IActionResult GetRequirementDetails(int requestId)
        {
            return Ok(new
            {
                requestId = requestId,
                requestDate = "2025-01-15",
                branchCode = "BRN001",
                zone = "North",
                userName = "John Doe",
                requirement = "Office Supplies",
                reasonOfRequirement = "Monthly stock replenishment",
                remarks = "Urgent",
                quantity = 10,
                adminTAT = "2025-01-20",
                adminPriority = "HIGH"
            });
        }

        [HttpPost("approve")]
        public IActionResult ApproveRequirement([FromBody] ApprovalRequestDto request)
        {
            return Ok(new { message = "Data Saved Successfully!", success = true });
        }

        [HttpPost("reject")]
        public IActionResult RejectRequirement([FromBody] RejectionRequestDto request)
        {
            return Ok(new { message = "Request Rejected Successfully!", success = true });
        }

        [HttpGet("download-file")]
        public IActionResult DownloadFile([FromQuery] int requestId, [FromQuery] string fileType)
        {
            return Ok(new { message = "File download endpoint", fileName = $"{fileType}_file.pdf" });
        }

        [HttpGet("export")]
        public IActionResult ExportToExcel([FromQuery] string requestStatus = "")
        {
            return Ok(new { message = "Excel export endpoint", downloadUrl = "/downloads/branch_requirements.xls" });
        }

        [HttpGet("user-level")]
        public IActionResult CheckUserLevel()
        {
            return Ok(new { userLevel = "L3" });
        }
    }

}

public class ApprovalRequestDto
    {
        public int RequestId { get; set; }
        public int Quantity { get; set; }
        public DateTime? AdminTAT { get; set; }
        public string AdminPriority { get; set; }
        public decimal AdminQuotation1 { get; set; }
        public decimal AdminQuotation2 { get; set; }
        public decimal AdminQuotation3 { get; set; }
        public string Remarks { get; set; }
    }

    public class RejectionRequestDto
    {
        public int RequestId { get; set; }
        public string Remarks { get; set; }
    }