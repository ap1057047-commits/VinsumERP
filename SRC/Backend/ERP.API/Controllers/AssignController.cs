using Microsoft.AspNetCore.Mvc;
using MediatR;
using ERP.Application.Queries;
using ERP.Application.Commands;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AssignController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("branches")]
        public async Task<IActionResult> GetBranches()
        {
            try
            {
                var result = await _mediator.Send(new GetBranchesForAssignQuery());
                var list = result.Select(b => new
                {
                    VAL = b.BranchId,
                    TEXT = $"{b.BranchId} > {b.BranchName}"
                });
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees([FromQuery] string prefix = "")
        {
            try
            {
                var result = await _mediator.Send(new GetEmployeesQuery { Prefix = prefix });
                // return legacy-style strings: Branch > UserName > UserCode/EmplId
                var list = result.Select(e =>
                    string.Join(" > ", new[] { e.Branch, e.UserName ?? e.Descr, e.EmplId }.Where(s => !string.IsNullOrWhiteSpace(s)))
                );
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("branch-entries")]
        public async Task<IActionResult> GetBranchEntries([FromQuery] string branch)
        {
            if (string.IsNullOrWhiteSpace(branch)) return BadRequest("branch required");
            try
            {
                var result = await _mediator.Send(new GetBranchEntriesQuery { BranchId = branch });
                var list = result.Select(e => $"{e.BranchId} > {e.UserName} > {e.EmplId}");
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            try
            {
                var result = await _mediator.Send(new GetDepartmentsQuery());
                var list = result.Select(d => new
                {
                    VAL = d.DeptId,
                    TEXT = d.Descr
                });
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("department-entries")]
        public async Task<IActionResult> GetDepartmentEntries([FromQuery] string department)
        {
            if (string.IsNullOrWhiteSpace(department)) return BadRequest("department required");
            try
            {
                var result = await _mediator.Send(new GetDepartmentEntriesQuery { DeptId = department });
                // legacy expects EmployeeMaster.BRANCH as first segment (employee branch)
                var list = result.Select(e => $"{e.Branch} > {e.UserName} > {e.EmplId}");
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("department-employees")]
        public async Task<IActionResult> GetDepartmentEmployees([FromQuery] string department, [FromQuery] string prefix = "")
        {
            try
            {
                var result = await _mediator.Send(new GetDepartmentEmployeesQuery { DeptId = department });
                var list = result
                    .Where(e => string.IsNullOrEmpty(prefix) ||
                               e.UserName.Contains(prefix, StringComparison.OrdinalIgnoreCase) ||
                               e.EmplId.Contains(prefix, StringComparison.OrdinalIgnoreCase))
                    .Select(e => $"{e.UserName} > {e.Descr} > {e.EmplId}");
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class SaveBranchModel
        {
            public string Branch { get; set; }
            public List<string> Employees { get; set; }
        }

        [HttpPost("save-branch")]
        public async Task<IActionResult> SaveBranch([FromBody] SaveBranchModel model)
        {
            if (model == null) return BadRequest("payload required");
            if (string.IsNullOrWhiteSpace(model.Branch)) return BadRequest("branch required");
            try
            {
                var result = await _mediator.Send(new SaveBranchCommand
                {
                    BranchId = model.Branch,
                    Employees = model.Employees
                });
                return Ok(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class SaveDepartmentModel
        {
            public string Department { get; set; }
            public string DepartmentName { get; set; }
            public List<string> Employees { get; set; }
        }

        [HttpPost("save-department")]
        public async Task<IActionResult> SaveDepartment([FromBody] SaveDepartmentModel model)
        {
            if (model == null) return BadRequest("payload required");
            if (string.IsNullOrWhiteSpace(model.Department)) return BadRequest("department required");
            try
            {
                var result = await _mediator.Send(new SaveDepartmentCommand
                {
                    DeptId = model.Department,
                    DepartmentName = model.DepartmentName,
                    Employees = model.Employees
                });
                return Ok(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        
    }
}
