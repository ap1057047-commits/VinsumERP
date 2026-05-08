using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DressAssignApprovalController : ControllerBase
    {
        [HttpGet("shirt-stock")]
        public IActionResult GetShirtStock()
        {
            return Ok(new[]
            {
                new
                {
                    size = "M",
                    totalFullSleeveInStock = 100,
                    totalFullSleeveIssued = 30,
                    totalFullSleeveRemained = 70,
                    totalHalfSleeveInStock = 80,
                    totalHalfSleeveIssued = 20,
                    totalHalfSleeveRemained = 60
                },
                new
                {
                    size = "L",
                    totalFullSleeveInStock = 120,
                    totalFullSleeveIssued = 40,
                    totalFullSleeveRemained = 80,
                    totalHalfSleeveInStock = 90,
                    totalHalfSleeveIssued = 25,
                    totalHalfSleeveRemained = 65
                }
            });
        }

        [HttpGet("employees")]
        public IActionResult GetEmployees()
        {
            return Ok(new[]
            {
                new { empId = "E001" },
                new { empId = "E002" }
            });
        }

        [HttpGet("branches")]
        public IActionResult GetBranches()
        {
            return Ok(new[]
            {
                new { branch = "MUM" },
                new { branch = "DEL" }
            });
        }

        [HttpGet("dress-details")]
        public IActionResult GetDressDetails([FromQuery] string empId = "", [FromQuery] string branch = "")
        {
            return Ok(new[]
            {
                new
                {
                    branch = "MUM",
                    empId = "E001",
                    empName = "John Doe",
                    shirtSize = "M",
                    type = "Full Sleeve",
                    issueDate = "15-Jan-2025",
                    halfNosIssue = 0,
                    fullNosIssue = 2
                }
            });
        }

        [HttpPost("assign-dress")]
        public IActionResult AssignDress([FromBody] object assignData)
        {
            return Ok(new { message = "Data Submitted successfully!", success = true });
        }

        [HttpGet("export")]
        public IActionResult ExportDressAssignment()
        {
            return Ok(new { message = "Excel export", downloadUrl = "/downloads/uniform_assigned.xls" });
        }
    }
}