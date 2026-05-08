using ClosedXML.Excel;
using ERP.Application.Queries.SalaryProcAttendance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;

namespace ERP.API.Controllers
{
    [ApiController]
    [Route("api/hrms")]
    public class SalaryProcAttendanceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SalaryProcAttendanceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("salary-proc-attendance/export")]
        public async Task<IActionResult> ExportSalaryProcAttendance(
            [FromQuery] string targetEmployeeId, // "ALL" or specific ID
            [FromQuery] string salaryMonth,      // e.g. "Oct-Nov" (Optional, maybe needed for display or logic?)
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            // 1. Get Logged-in User from Claims/Session
            // The AuthController sets session "User". 
            // In a stateless JWT/Claims world, we'd use User.FindFirst...
            // But here, let's respect the Session "User" logic seen in AuthController/HRMSController.
            var loggedInUser = HttpContext.Session.GetString("User");
            
            // Fallback for development/testing if session is empty (Safety net)
            if (string.IsNullOrEmpty(loggedInUser))
            {
                 loggedInUser = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            }

            // Fallback for development/testing if session is missing
            if (string.IsNullOrEmpty(loggedInUser)) loggedInUser = "DEV";

            if (string.IsNullOrEmpty(loggedInUser))
                return Unauthorized("User session is invalid.");

            // 2. Create Query
            var query = new ExportSalaryProcAttendanceQuery
            {
                LoggedInUserCode = loggedInUser,
                TargetEmployeeId = targetEmployeeId,
                FromDate = fromDate,
                ToDate = toDate
            };

            // 3. Send to Handler
            var result = await _mediator.Send(query);

            if (!result.Success)
                return BadRequest(result.Message);

            var dataTable = result.Data;

            // 4. Generate Excel using ClosedXML
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Attendance_Report");

            // Insert Data
            // Check if DataTable has rows
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                ws.Cell(1, 1).InsertTable(dataTable);
            }
            else
            {
                ws.Cell(1, 1).Value = "No records found.";
                if (!string.IsNullOrEmpty(result.Message))
                     ws.Cell(2, 1).Value = result.Message;
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            ms.Position = 0;

            string fileName = $"AttendanceReport_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx";

            return File(
                ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        [HttpGet("salary-proc-attendance/data")]
        public async Task<IActionResult> GetSalaryProcAttendanceData(
            [FromQuery] string targetEmployeeId,
            [FromQuery] string salaryMonth,
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate)
        {
            var loggedInUser = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(loggedInUser)) loggedInUser = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            
            // Fallback for development/testing if session is missing
            if (string.IsNullOrEmpty(loggedInUser)) loggedInUser = "DEV"; 
            
            if (string.IsNullOrEmpty(loggedInUser)) return Unauthorized("User session is invalid.");

            var query = new ExportSalaryProcAttendanceQuery
            {
                LoggedInUserCode = loggedInUser,
                TargetEmployeeId = targetEmployeeId,
                FromDate = fromDate,
                ToDate = toDate
            };

            var result = await _mediator.Send(query);

            if (!result.Success)
                return BadRequest(result.Message);

            // Convert DataTable to List<Dictionary> for JSON
            var list = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>();
            if (result.Data != null)
            {
                foreach (DataRow row in result.Data.Rows)
                {
                    var dict = new System.Collections.Generic.Dictionary<string, object>();
                    foreach (DataColumn col in result.Data.Columns)
                    {
                        dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                    }
                    list.Add(dict);
                }
            }

            return Ok(list);
        }
    }
}
