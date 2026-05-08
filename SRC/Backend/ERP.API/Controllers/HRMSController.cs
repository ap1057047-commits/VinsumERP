
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.InkML;
using ERP.Application.AttendanceReportHRMS;
using ERP.Application.DTOs;
using ERP.Application.DTOs.Employee;
using ERP.Application.DTOs.HRMS;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

[Route("api/HRMS")]
[ApiController]
public class HRMSController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly HRMSQueryHandler _handler;
    private object _query;
    private object _queryHandler;

    public HRMSController(
        IMediator mediator,
        HRMSQueryHandler handler)
    {
        _mediator = mediator;
        _handler = handler;
    }

    [HttpGet("ping")]
    public IActionResult Ping() => Ok("Pong form HRMS");

    // existing birthdays API (MediatR)
    [HttpGet("birthdays/month")]
    public async Task<IActionResult> GetBirthdays()
    {
        var result = await _mediator.Send(new HRMQuery());
        return Ok(result);
    }

    // ✅ Dashboard Alerts API (DIRECT handler call)
    [HttpGet("dashboard/alerts")]
    public async Task<IActionResult> GetDashboardAlerts(
        [FromQuery] int divCode,
        [FromQuery] string appName,
        CancellationToken cancellationToken)
    {
        var result = await _handler.GetDashboardLandingData(
            divCode,
            appName,
            cancellationToken
        );

        return Ok(result);
    }



    [HttpGet("login/info")]
    public async Task<IActionResult> GetLoginInfo(
    [FromQuery] int divCode,
    CancellationToken cancellationToken)
    {
        var result = await _handler.GetLoginInfoDetails(
            divCode,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("login/change")]
    public async Task<IActionResult> ChangeLoginInfo(
    [FromQuery] int divCode,
    [FromQuery] string branchCode,
    [FromQuery] int acYearCode,   // ✅ string → int
    CancellationToken cancellationToken)
    {
        var result = await _handler.ChangeLoginInfo(
            divCode,
            branchCode,
            acYearCode,
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("menu/bind")]
    public async Task<IActionResult> BindMenu(
    [FromQuery] int divCode,
    [FromQuery] string appName,
    [FromQuery] string userId,
    [FromQuery] string userDept,
    [FromQuery] string userFunc,
    [FromQuery] bool isAdmin,
    CancellationToken cancellationToken)
    {
        var result = await _handler.GetBindMenuData(
            divCode,
            appName,
            userId,
            userDept,
            userFunc,
            isAdmin,
            cancellationToken);

        return Ok(result);
    }



    [HttpGet("business-units")]
    public async Task<IActionResult> BusinessUnits(
          string divCode,
          CancellationToken ct)
          => Ok(await _handler.GetBusinessUnits(divCode, ct));

    [HttpGet("branches")]
    public async Task<IActionResult> Branches(
        string divCode,
        CancellationToken ct)
        => Ok(await _handler.GetBranches(divCode, ct));

    [HttpGet("employees/active")]
    public async Task<IActionResult> ActiveEmployees(
        string divCode,
        CancellationToken ct)
        => Ok(await _handler.GetActiveEmployees(divCode, ct));

    [HttpGet("asset/list")]
    public async Task<IActionResult> GetAssetList(
        string divCode,
        CancellationToken ct)
        => Ok(await _handler.GetAssetList(divCode, ct));

    [HttpGet("aadhar-verify")]
    public async Task<IActionResult> AadharVerify(
        [FromQuery] string divCode,
        [FromQuery] string aadharNo,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode) || string.IsNullOrEmpty(aadharNo))
        {
            return BadRequest("DivCode and AadharNo are required.");
        }

        var result = await _handler.VerifyAadharAsync(
            divCode,
            aadharNo,
            cancellationToken);

        return Ok(result); // result will be the name or empty string
    }


    // 🔹 Degree / Qualification Dropdown
    [HttpGet("qualification/list")]
    public async Task<IActionResult> GetQualifications(
        [FromQuery] string divCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode))
            return BadRequest("divCode is required");

        var result = await _handler.GetQualificationsAsync(divCode, cancellationToken);
        return Ok(result);
    }

    // 🔹 University / Board Dropdown
    [HttpGet("university/list")]
    public async Task<IActionResult> GetUniversities(
        [FromQuery] string divCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode))
            return BadRequest("divCode is required");

        var result = await _handler.GetUniversitiesAsync(divCode, cancellationToken);
        return Ok(result);
    }



    [HttpGet("experience")]
    public async Task<IActionResult> GetExperience(
       [FromQuery] int? divCode,
       CancellationToken cancellationToken)
    {
        if (divCode == null)
            return BadRequest("divCode is required");

        var result = await _handler.GetExperienceAsync(divCode, cancellationToken);
        return Ok(result);
    }

    // --- Task Assignment Dropdowns ---






    [HttpGet("family")]
    public async Task<IActionResult> GetFamily(
        [FromQuery] string emplId,
        [FromQuery] int? divCode,
        CancellationToken cancellationToken)
    {
        if (divCode == null || string.IsNullOrWhiteSpace(emplId))
            return BadRequest("divCode and emplId are required");

        var result = await _handler.GetFamilyAsync(emplId, divCode, cancellationToken);
        return Ok(result);
    }


    // Endpoints for Family and Reference updates have been deleted as per user request.


    [HttpGet("documents")]
    public async Task<IActionResult> GetDocuments(
        [FromQuery] int? divCode,
        CancellationToken cancellationToken)
    {
        if (divCode == null)
            return BadRequest("divCode is required");

        var result = await _handler.GetDocumentsAsync(divCode, cancellationToken);
        return Ok(result);
    }




    // 🔍 DEBUG: Check if route exists via Browser
    [HttpGet("employee/create")]
    public IActionResult CheckCreateRoute() => Ok("Create Employee Route Exists!");

    [HttpPost("employee/create")]
    // [Consumes("multipart/form-data")] // Removed to allow auto-detection
    public async Task<IActionResult> CreateEmployee(
      [FromForm] CreateEmployeeRequestDto request,
      CancellationToken cancellationToken)
    {
        // ✅ SAFE parsing
        if (!string.IsNullOrWhiteSpace(request.QualificationsJson)
            && request.QualificationsJson.TrimStart().StartsWith("["))
        {
            request.Qualifications =
                JsonSerializer.Deserialize<List<EmployeeQualificationDto>>(
                    request.QualificationsJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
        }
        else
        {
            request.Qualifications = new();
        }

        var result = await _handler.CreateEmployeeAsync(
            request,
            request.ProfileFile,
            cancellationToken);

        return Ok(result);
    }



    [HttpGet("search")]
    public async Task<IActionResult> SearchEmployee(
       [FromQuery] string searchInp,
       [FromQuery] string divCode,
       CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(searchInp))
            return Ok(new List<EmployeeSearchDto>());

        if (string.IsNullOrWhiteSpace(divCode))
            return BadRequest("divCode required");

        var result = await _handler.SearchEmployeeAsync(
            searchInp,
            divCode,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("employee/details")]
    public async Task<IActionResult> GetEmployeeDetails(
    [FromQuery] string emplId,
    [FromQuery] string divCode,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(emplId))
            return BadRequest("emplId is required");

        if (string.IsNullOrWhiteSpace(divCode))
            return BadRequest("divCode is required");

        var result = await _handler.GetEmployeeDetails(
            emplId,
            divCode,
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("job-data")]
    public async Task<IActionResult> GetJobData(
        string emplId,
        string divCode,
        CancellationToken cancellationToken)
    {
        return Ok(await _handler.GetJobData(emplId, divCode, cancellationToken));
    }

    [HttpGet("employee-documents")]
    public async Task<IActionResult> GetDocData(
       string emplId,
       string divCode,
       CancellationToken cancellationToken)
    {
        var docs = await _handler.GetDocData(emplId, divCode, cancellationToken);
        Console.WriteLine($"[DEBUG] GetDocData: EmplId={emplId}, DivCode={divCode}, Found={docs?.Count ?? 0} docs");
        return Ok(docs);
    }

    [HttpGet("employee-references")]
    public async Task<IActionResult> GetRefData(
        string emplId,
        string divCode,
        CancellationToken cancellationToken)
    {
        return Ok(await _handler.GetRefData(emplId, divCode, cancellationToken));
    }



    [HttpPost("update-personal")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateEmployeePersonal(
    [FromForm] UpdateEmployeePersonalRequest request,
    CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetString("User");
        if (string.IsNullOrEmpty(userId)) userId = "DEV_USER"; // Temporary bypass for testing
        // if (string.IsNullOrEmpty(userId))
        //    return Unauthorized("Session expired");

        var success = await _handler.UpdateEmployeePersonalDetails(
            request,
            userId,
            cancellationToken);

        return success
            ? Ok("Personal details updated successfully")
            : BadRequest("Update failed");
    }








    // 🎓 Get Employee Qualifications
    [HttpGet("employee/qualifications")]
    public async Task<IActionResult> GetEmployeeQualifications(
        [FromQuery] string emplId,
        [FromQuery] int? divCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(emplId) || divCode == null)
            return BadRequest("emplId and divCode are required");

        var result = await _handler.GetEmployeeQualifications(emplId, divCode, cancellationToken);
        return Ok(result);
    }

    [HttpPost("employee/qualifications/update")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateEmployeeQualifications(
        [FromForm] UpdateEmployeeQualificationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetString("User");
        if (string.IsNullOrEmpty(userId)) userId = "DEV_USER"; 

        if (string.IsNullOrEmpty(request.EmplId) || string.IsNullOrEmpty(request.DivCode))
            return BadRequest("Employee ID and DivCode are required.");

        var success = await _handler.UpdateEmployeeQualifications(request, userId, cancellationToken);

        return success
            ? Ok("Qualifications Updated Successfully")
            : BadRequest("Failed to update qualifications");
    }

    [HttpPost("employee/qualifications/create")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> CreateEmployeeQualifications(
    [FromForm] UpdateEmployeeQualificationRequest request,
    CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetString("User");
        if (string.IsNullOrEmpty(userId)) userId = "DEV_USER";

        if (string.IsNullOrEmpty(request.EmplId) || string.IsNullOrEmpty(request.DivCode))
            return BadRequest("Employee ID and DivCode are required.");

        // The handler uses upsert logic (Insert if not exists, Update if exists)
        // So safe to reuse for Create
        var success = await _handler.UpdateEmployeeQualifications(request, userId, cancellationToken);

        return success
            ? Ok("Qualifications Created Successfully")
            : BadRequest("Failed to create qualifications");
    }

    [HttpGet("employee/experience")]
    public async Task<IActionResult> GetEmployeeExperience(
        [FromQuery] string emplId,
        [FromQuery] int? divCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(emplId) || divCode == null)
            return BadRequest("emplId and divCode are required");

        var result = await _handler.GetEmployeeExperience(emplId, divCode, cancellationToken);
        return Ok(result);
    }

    [HttpPost("employee/experience/update")]
    public async Task<IActionResult> UpdateEmployeeExperience(
        [FromBody] UpdateEmployeeExperienceRequest request,
        CancellationToken cancellationToken)
    {
        try 
        {
            if (request == null) return BadRequest("Request body is empty");
            
            Console.WriteLine($"[DEBUG] UpdateExperience: EmplId={request.EmplId}, Div={request.DivCode}, Count={request.ExperienceDetails?.Count}");

            if (string.IsNullOrEmpty(request.EmplId))
                return BadRequest("Employee ID is required.");

            // Default values if missing
            request.DivCode ??= 1;
            request.UpdatedBy ??= "Admin";

            var success = await _handler.UpdateEmployeeExperience(request, cancellationToken);
            
            return success
                ? Ok("Experience Updated Successfully")
                : BadRequest("Failed to update experience");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("document/download")]
    public async Task<IActionResult> DownloadDocument([FromQuery] string path)
    {
        if (string.IsNullOrEmpty(path)) return BadRequest("Path is required");

        // Security check: simple traversal prevention
        if (path.Contains("..")) return BadRequest("Invalid path");

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), path);
        if (!System.IO.File.Exists(filePath))
            return NotFound("File not found");

        var bytes = await System.IO.File.ReadAllBytesAsync(filePath);
        var mimeType = "application/octet-stream";
        var ext = Path.GetExtension(filePath).ToLower();
        if (ext == ".pdf") mimeType = "application/pdf";
        else if (ext == ".jpg" || ext == ".jpeg") mimeType = "image/jpeg";
        else if (ext == ".png") mimeType = "image/png";

        return File(bytes, mimeType, Path.GetFileName(filePath));
    }



    [HttpPost("upload-document")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadDocument(
        [FromForm] DocumentUploadRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = HttpContext.Session.GetString("User");
          if (string.IsNullOrEmpty(userId)) userId = "DEV_USER"; // Temporary bypass for testing
        // if (string.IsNullOrEmpty(userId))
        //    return Unauthorized("Session expired");

        bool success = await _handler.UploadDocumentAsync(request, userId, cancellationToken);
        
        return success ? Ok("Document Uploaded Successfully") : BadRequest("Document Upload Failed");
    }

    [HttpPost("contact-address-update")]
    public async Task<IActionResult> UpdateEmployeeAddress(
        [FromBody] UpdateEmployeeAddressRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null) return BadRequest("Request body is empty");
        request.UpdatedBy ??= "Admin";

        var (success, message) = await _handler.UpdateEmployeeAddress(request, cancellationToken);
        return success ? Ok("Address Updated Successfully") : BadRequest(message);
    }

    [HttpPost("contact-family-update")]
    public async Task<IActionResult> UpdateEmployeeFamily(
        [FromBody] UpdateEmployeeFamilyRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null) return BadRequest("Request body is empty");
        request.UpdatedBy ??= "Admin";

        var (success, message) = await _handler.UpdateEmployeeFamily(request, cancellationToken);
        return success ? Ok("Family Details Updated Successfully") : BadRequest(message);
    }

    [HttpPost("contact-reference-update")]
    public async Task<IActionResult> UpdateEmployeeReference(
        [FromBody] UpdateEmployeeReferenceRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null) return BadRequest("Request body is empty");
        request.UpdatedBy ??= "Admin";

        var (success, message) = await _handler.UpdateEmployeeReference(request, cancellationToken);
        return success ? Ok("Reference Details Updated Successfully") : BadRequest(message);
    }

    [HttpPost("bank-update")]
    public async Task<IActionResult> UpdateEmployeeBank([FromBody] UpdateEmployeeBankRequest req, CancellationToken cancellationToken)
    {
        var result = await _handler.UpdateEmployeeBank(req, cancellationToken);
        if (result.Success) return Ok(result.Message);
        return BadRequest(result.Message);
    }

    [HttpGet("ifsc-lookup/{ifsc}")]
    public async Task<IActionResult> LookupIfsc(string ifsc)
    {
        try
        {
            using var client = new System.Net.Http.HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "ERP-App");
            var response = await client.GetAsync($"https://ifsc.razorpay.com/{ifsc}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Ok(content);
            }

            return NotFound("IFSC Code not found");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error fetching IFSC details: {ex.Message}");
        }
        }

    [HttpPost("job-update")]
    public async Task<IActionResult> UpdateJobInfo([FromBody] UpdateJobInfoRequest req, CancellationToken cancellationToken)
    {
        var result = await _handler.UpdateJobInfo(req, cancellationToken);
        if (result.Success) return Ok(result.Message);
        return BadRequest(result.Message);
    }

    // =================================================================================
    // ATTENDANCE REPORT ENDPOINTS
    // =================================================================================

    [HttpGet("attendance-report/business-units")]
    public async Task<IActionResult> GetAttendanceBusinessUnits([FromQuery] int divCode)
    {
        var result = await _mediator.Send(new ERP.Application.AttendanceReportHRMS.GetBusinessUnitsQuery(divCode.ToString()));
        return Ok(result);
    }

    [HttpGet("attendance-report/zones")]
    public async Task<IActionResult> GetAttendanceZones([FromQuery] int divCode)
    {
        var result = await _mediator.Send(new ERP.Application.AttendanceReportHRMS.GetZonesQuery(divCode.ToString()));
        return Ok(result);
    }

    [HttpGet("attendance-report/branches")]
    public async Task<IActionResult> GetAttendanceBranches([FromQuery] int divCode, [FromQuery] string zoneCode)
    {
        var result = await _mediator.Send(new ERP.Application.AttendanceReportHRMS.GetBranchesByZoneQuery(divCode.ToString(), zoneCode));
        return Ok(result);
    } 

    [HttpGet("attendance-report/generate")]
    public async Task<IActionResult> GetAttendanceReport(
        [FromQuery] int divCode,
        [FromQuery] string zoneCode,
        [FromQuery] string branchCode,
        [FromQuery] string whCode,
        [FromQuery] string fromDate,
        [FromQuery] string toDate,
        [FromQuery] string targetEmployeeId = null)
    {
        // Note: TargetEmployeeId is not currently supported by the backend Query/Handler, ignoring it for now.
        var query = new ERP.Application.AttendanceReportHRMS.GetAttendanceReportQuery(divCode.ToString(), zoneCode, branchCode, whCode, fromDate, toDate);
        var result = await _mediator.Send(query);
        return Ok(result);
    }


    // GET: api/hrms/managers?divCode=01
 

    // GET: api/manager/managers?divCode=001
    [HttpGet("managers")]
    public async Task<ActionResult<List<ManagerDto>>> GetManagers(
        [FromQuery] string divCode,
        CancellationToken cancellationToken)
    {
        // Validation
        if (string.IsNullOrEmpty(divCode))
            return BadRequest("DivCode is required");

        try
        {
            // 2. Yahan _managerData use kiya (jo constructor se aa raha hai)
            var result = await _handler.GetManagers(divCode, cancellationToken);

            if (result == null) return NotFound();

            return Ok(result);
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }


    [HttpGet("attendance-report")]
    public async Task<IActionResult> GetAttendance(
    string div,
    string mngrCode,
    string userCode,
    string month,
    CancellationToken cancellationToken)
    {
        var dt = await _handler.GetAttendanceReport(
            div,
            month,
            mngrCode,
            userCode,
            cancellationToken);

        if (dt.Rows.Count == 0)
            return Ok(new List<AttendanceResponse>());

        var list = dt.AsEnumerable().Select(row => new AttendanceResponse
        {
            Zone = row["ACTR_CODE"]?.ToString(),
            BranchName = row["BRANCH_NAME"]?.ToString(),
            EmployeeCode = row["EMPLID"]?.ToString(),
            EmployeeName = row["EMP_NAME"]?.ToString(),

            Col1 = row["COL1"]?.ToString(),
            Col2 = row["COL2"]?.ToString(),
            Col3 = row["COL3"]?.ToString(),
            Col4 = row["COL4"]?.ToString(),
            Col5 = row["COL5"]?.ToString(),
            Col6 = row["COL6"]?.ToString(),
            Col7 = row["COL7"]?.ToString(),
            Col8 = row["COL8"]?.ToString(),
            Col9 = row["COL9"]?.ToString(),
            Col10 = row["COL10"]?.ToString(),
            Col11 = row["COL11"]?.ToString(),
            Col12 = row["COL12"]?.ToString(),
            Col13 = row["COL13"]?.ToString(),
            Col14 = row["COL14"]?.ToString(),
            Col15 = row["COL15"]?.ToString(),
            Col16 = row["COL16"]?.ToString(),
            Col17 = row["COL17"]?.ToString(),
            Col18 = row["COL18"]?.ToString(),
            Col19 = row["COL19"]?.ToString(),
            Col20 = row["COL20"]?.ToString(),
            Col21 = row["COL21"]?.ToString(),
            Col22 = row["COL22"]?.ToString(),
            Col23 = row["COL23"]?.ToString(),
            Col24 = row["COL24"]?.ToString(),
            Col25 = row["COL25"]?.ToString(),
            Col26 = row["COL26"]?.ToString(),
             Col27 = row["COL27"]?.ToString(),
            Col28 = row["COL28"]?.ToString(),
            Col29 = row["COL29"]?.ToString(),
            Col30 = row["COL30"]?.ToString(),
            Col31 = row["COL31"]?.ToString()
        }).ToList();

        return Ok(list);
    }

    [HttpGet("employees")]
    public async Task<ActionResult<List<HrmsDropdownDto>>> GetEmployees(
    [FromQuery] string divCode,
    [FromQuery] string departmentCode,
    CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode) || string.IsNullOrEmpty(departmentCode))
            return BadRequest();

        var result = await _handler.GetEmployees(divCode, departmentCode, cancellationToken);

        return Ok(result);
    }

    [HttpGet("employees-by-manager")]
    public async Task<ActionResult<List<HrmsDropdownDto>>> GetEmployeesByManager(
        [FromQuery] string divCode,
        [FromQuery] string mngrCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode))
            return BadRequest("DivCode is required");

        var result = await _handler.GetEmployeesByManager(divCode, mngrCode, cancellationToken);
        return Ok(result);
    }

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments(
    [FromQuery] string divCode,
    CancellationToken cancellationToken)
    {
        var result = await _handler.GetDepartmentsMaster(divCode, cancellationToken);
        return Ok(result);
    }


    [HttpGet("kra-master")]
    public async Task<ActionResult<List<HrmsDropdownDto>>> GetKraMaster(
        [FromQuery] string departmentCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(departmentCode))
            return BadRequest("DepartmentCode is required");

        var result = await _handler.GetKraMaster(departmentCode, cancellationToken);

        return Ok(result);
    }

    [HttpGet("KRASUBData")]
    public async Task<ActionResult<List<KRASUBData>>> GetKraSubMaster(
        [FromQuery] string kraGroupId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(kraGroupId))
                return BadRequest("kraGroupId is required");

            var result = await _handler.Getkrasub(kraGroupId, cancellationToken);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }


    [HttpPost("SubmitKraTask")]
    public async Task<IActionResult> AssignTask(
        [FromBody] KRaTaskCreateDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _handler
            .InsertKraTaskMultipleAsync(dto, cancellationToken);

        return Ok(new
        {
            Success = true,
            Message = "Task Assigned Successfully",
            RowsInserted = result
        });
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<KraTaskDto>>> GetKraTasks(
    CancellationToken cancellationToken)
    {
        var result = await _handler.GetKraTasks(cancellationToken);
        return Ok(result);
    }


    [HttpGet("labour-attendance")]
    public async Task<IActionResult> GetLabourAttendance(
        [FromQuery] string divCode,
        [FromQuery] string month,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode))
            return BadRequest("DivCode is required");

        if (string.IsNullOrEmpty(month))
            return BadRequest("Month is required");

        var result = await _handler
            .GetLabourAttendance(divCode, month, cancellationToken);

         return Ok(result);
    }


    [HttpGet("GetBranches")]
    public async Task<IActionResult> GetBranches(
        string zoneCode,
        string divCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(zoneCode))
            return BadRequest("Zone Code is required");

        var result = await _handler.GetBranches(zoneCode, divCode, cancellationToken);

        return Ok(result);
    }



    [HttpGet("GetEarlyInTime")]
    public async Task<IActionResult> GetEarlyInTimeReport(
       string Div,
       string ZoneCode,
       string Branch,
       string UserCode,
       string FromDate,
       string ToDate,
       string InTime,
       string OutTime)
    {
        var result = await _handler.GetEarlyInTime(
            Div,
            ZoneCode,
            Branch,
            UserCode,
            FromDate,
            ToDate,
            InTime,
            OutTime);

        return Ok(result);
    }





    //[HttpGet("EmployeesData")]
    //public async Task<IActionResult> GetEmployeesData(
    //[FromQuery] string divCode,
    //[FromQuery] string departmentCode,
    //CancellationToken cancellationToken)
    //{
    //    if (string.IsNullOrWhiteSpace(divCode) || string.IsNullOrWhiteSpace(departmentCode))
    //        return BadRequest("Division and Department are required.");

    //    var employees = await _handler.GetEmployeesData(divCode, departmentCode, cancellationToken);

    //    return Ok(employees);
    //}



    //[HttpPost("EmployeesData")]
    //public async Task<IActionResult> GetEmployeesData(
    //[FromBody] DepartmentDto request,
    //CancellationToken cancellationToken)
    //{
    //    if (string.IsNullOrWhiteSpace(request.DivCode) || string.IsNullOrWhiteSpace(request.DepartmentCode))
    //        return BadRequest("Division and Department are required.");

    //    var employees = await _handler.GetEmployeesData(request.DivCode, request.DepartmentCode, cancellationToken);

    //    return Ok(employees);
    //}

    [HttpGet("GetEmpMasterReport")]
    public async Task<IActionResult> GetEmpMasterReport(
        string divCode,
        string branchCode,
        CancellationToken cancellationToken)
    {
        // ✅ Validation
        if (string.IsNullOrEmpty(divCode))
            return BadRequest("Division Code is required");

        var result = await _handler.GetEmployeesAsync(divCode, branchCode, cancellationToken);

        if (result == null || !result.Any())
            return NotFound("No employees found");

        return Ok(result);
    }


    [HttpGet("GetAttendResultReport")]
    public async Task<IActionResult> GetAttendResultReport(
        string div,
        string zoneCode,
        string branch,
      
        string month)
    {
        if (string.IsNullOrEmpty(div))
            return BadRequest("Division Code is required");

        if (string.IsNullOrEmpty(month))
            return BadRequest("Month is required");

        var result = await _handler.GetAttendResultReport(
            div,
            zoneCode,
            branch,
    
            month);

        return Ok(result);
    }


    //// ✅ GET: api/HRMS/branches-by-zone?zoneCode=GGCO&divCode=1
    //[HttpGet("branches-by-zone")]
    //public async Task<IActionResult> GetBranchesByZone(
    //    string zoneCode,
    //    string divCode,
    //    CancellationToken cancellationToken)
    //{
    //    try
    //    {
    //        var result = await _mediator.Send(
    //            new GetBranchesByZoneQuery
    //            {
    //                ZoneCode = zoneCode,
    //                DivCode = divCode
    //            },
    //            cancellationToken
    //        );

    //        return Ok(result);
    //    }
    //    catch (Exception ex)
    //    {
    //        return BadRequest(new
    //        {
    //            Message = "Error fetching branches",
    //            Error = ex.Message
    //        });
    //    }
    //}



    [HttpGet("labour-attendance-time")]
    public async Task<IActionResult> GetLabourAttendanceTime(
        string div,
        string zoneCode,
        string branch,
        string month,
        CancellationToken cancellationToken)
    {
        var result = await _handler.GetLabourAttendanceData(
            div,
            zoneCode,
            branch,
            month,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("attendance-in-time")]
    public async Task<IActionResult> GetAttendanceInTime(
    string div,
    string zoneCode,
    string branch,
    string month,
    CancellationToken cancellationToken)
    {
        var result = await _handler.AttendanceInTime(
            div,
            zoneCode,
            branch,
            month,
            cancellationToken);

        return Ok(result);
    }


    // ✅ Employee Summary API
    [HttpGet("employee-summary")]
    public async Task<IActionResult> GetEmployeeSummary(CancellationToken cancellationToken)
    {
        try
        {
            var data = await _handler.GetEmployeeSummary(cancellationToken);

            if (data == null || data.Count == 0)
                return Ok(new List<EmployeeSummaryDto>());

            return Ok(data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                message = "Error fetching employee summary",
                error = ex.Message
            });
        }
    }


    [HttpGet("EmployeeResultData")]
    public async Task<IActionResult> EmployeeDataResult(
      [FromQuery] string divCode,
      [FromQuery] string branchCode,
      CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(divCode) || string.IsNullOrEmpty(branchCode))
        {
            return BadRequest("divCode and branchCode are required");
        }

        var result = await _handler.EmployeeDataResult(divCode, branchCode, cancellationToken);

        return Ok(result);
    }



    // ✅ GET API
    [HttpGet("GetLeaveRejectDetail")]
    public async Task<IActionResult> GetLeaveRejectDetail(
        string divCode,
        string branchCode,
        string empCode,
        CancellationToken cancellationToken)
    {
        try
        {
            var data = await _handler.GetLeaveRejectDetails(
                divCode,
                branchCode,
                empCode,
                cancellationToken
            );

            return Ok(data);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = "Error while fetching data",
                error = ex.Message
            });
        }
    }







    [HttpPost("UpdateLeaveStatus")]
    public async Task<IActionResult> UpdateLeaveStatus([FromBody] LeaveActionDto dto)
    {
        // ✅ 1. Validation
        if (dto == null)
            return BadRequest(new { success = false, message = "Invalid request" });

        if (string.IsNullOrWhiteSpace(dto.EmpId) || string.IsNullOrWhiteSpace(dto.SrNo))
            return BadRequest(new { success = false, message = "EmpId and SrNo are required" });

        if (dto.Status != "A" && dto.Status != "R")
            return BadRequest(new { success = false, message = "Invalid status (Use A/R)" });

        try
        {
            // ✅ 2. Call Service / QueryHandler
            var result = await _handler.UpdateLeaveStatus(dto);

            // ✅ 3. Response
            if (result)
            {
                return Ok(new
                {
                    success = true,
                    message = dto.Status == "A"
                        ? "Leave Approved Successfully"
                        : "Leave Rejected Successfully"
                });
            }

            return BadRequest(new
            {
                success = false,
                message = "Update failed"
            });
        }
        catch (Exception ex)
        {
            // ✅ 4. Error Handling
            return StatusCode(500, new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    [HttpPost("requisition/save")]
    public async Task<IActionResult> SaveManpowerRequisition([FromBody] RequesitionDto dto, CancellationToken cancellationToken)
    {
        if (dto == null)
            return BadRequest(new { success = false, message = "Invalid request" });

        try
        {
            var result = await _handler.SaveManpowerRequisition(dto, cancellationToken);
            if (result)
            {
                return Ok(new { success = true, message = "Requisition Saved Successfully" });
            }
            return BadRequest(new { success = false, message = "Failed to save requisition" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }
    [HttpGet("requisition/list")]
    public async Task<IActionResult> GetManpowerRequisitions(CancellationToken cancellationToken)
    {
        try
        {
            var result = await _handler.GetManpowerRequisitions(cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = ex.Message });
        }
    }
}
































































