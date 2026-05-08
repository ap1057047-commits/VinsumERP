using Microsoft.AspNetCore.Mvc;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BranchAccessController : ControllerBase
    {
        [HttpGet("search-employee")]
        public IActionResult SearchEmployee([FromQuery] string searchTerm)
        {
            return Ok(new[]
            {
                new { employeeCode = "1001", employeeName = "John Doe", display = "1001>John Doe" },
                new { employeeCode = "1002", employeeName = "Jane Smith", display = "1002>Jane Smith" }
            });
        }

        [HttpGet("employee-roles/{employeeCode}")]
        public IActionResult GetEmployeeRoles(string employeeCode)
        {
            return Ok(new[]
            {
                new { roleId = "R001", roleName = "Administrator" },
                new { roleId = "R002", roleName = "Manager" }
            });
        }

        [HttpGet("branch-access")]
        public IActionResult GetBranchAccess([FromQuery] string employeeCode, [FromQuery] string roleId)
        {
            return Ok(new
            {
                employeeCode,
                roleId,
                branches = new[]
                {
                    new
                    {
                        branchCode = "ALL",
                        branchName = "ALL BRANCHES",
                        zone = "ALL",
                        isAssigned = true
                    },
                    new
                    {
                        branchCode = "MUM",
                        branchName = "Mumbai",
                        zone = "West",
                        isAssigned = true
                    },
                    new
                    {
                        branchCode = "DEL",
                        branchName = "Delhi",
                        zone = "North",
                        isAssigned = false
                    }
                }
            });
        }

        [HttpPost("update-access")]
        public IActionResult UpdateBranchAccess([FromBody] object accessData)
        {
            return Ok(new
            {
                message = "Record: 3 Updated!",
                updatedCount = 3,
                success = true
            });
        }
    }
}