using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class ExportAppraisalReportNewQueryHandler
    : IRequestHandler<
        ExportAppraisalReportNewQuery,
        ApiResponseDto<List<AppraisalReportNewDto>>
      >
    {
        private readonly ERPContext _context;

        public ExportAppraisalReportNewQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<AppraisalReportNewDto>>> Handle(
            ExportAppraisalReportNewQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                if (request.JoinDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<List<AppraisalReportNewDto>>
                    {
                        Success = false,
                        Message = "Please Enter Joining Date !!"
                    };
                }

                string sql;

                if (request.ReportType == "P")
                {
                    sql = """
                    SELECT 
                        e.new_zone AS Zone,
                        c.BRANCH_CODE AS Branch,
                        d.DEPT_NAME AS Department,
                        b.EmplID,
                        CONCAT(
                            b.FIRST_NAME,' ',
                            b.MIDDLE_NAME,' ',
                            b.LAST_NAME
                        ) AS EmpName,
                        CONCAT(
                            f.FIRST_NAME,' ',
                            f.MIDDLE_NAME,' ',
                            f.LAST_NAME
                        ) AS SuprName,
                        FORMAT(b.DATE_OF_JOINING,'dd-MMM-yyyy') AS DOJ,
                        CONCAT(
                            DATEDIFF(month,b.DATE_OF_JOINING,@joinDate),
                            ' Mnth'
                        ) AS ServiceMonth,
                        NULL AS Appraisalating,
                        NULL AS AppraiseeStatus,
                        NULL AS AppraiserStatus
                    FROM VinsumHRMS.dbo.Hrm_Employee b
                    JOIN VinsumHRMS.dbo.HRM_JOB_DATA c ON b.emplid = c.emplid
                    JOIN VinsumHRMS.dbo.HRM_DEPARTMENT d ON c.DEPT_CODE = d.Dept_Code
                    JOIN Branch_Master e ON c.BRANCH_CODE = e.Branch_Code
                    JOIN VinsumHRMS.dbo.Hrm_Employee f ON b.SUPERVISOR_ID = f.EMPLID
                    LEFT JOIN AxpVinsum.dbo.AppraisalNew a ON b.EMPLID = a.EmplID
                    WHERE a.EmplID IS NULL
                      AND b.HR_STATUS = 'ACTIVE'
                      AND b.DATE_OF_JOINING < @joinDate
                    ORDER BY 1,2
                """;
                }
                else
                {
                    sql = """
                    SELECT 
                        e.new_zone AS Zone,
                        c.BRANCH_CODE AS Branch,
                        d.DEPT_NAME AS Department,
                        CAST(a.EmplID AS VARCHAR(20)) AS EmplID,
                        CONCAT(
                            b.FIRST_NAME,' ',
                            b.MIDDLE_NAME,' ',
                            b.LAST_NAME
                        ) AS EmpName,
                        CONCAT(
                            f.FIRST_NAME,' ',
                            f.MIDDLE_NAME,' ',
                            f.LAST_NAME
                        ) AS SuprName,
                        FORMAT(b.DATE_OF_JOINING,'dd-MMM-yyyy') AS DOJ,
                        CONCAT(
                            DATEDIFF(month,b.DATE_OF_JOINING,@joinDate),
                            ' Mnth'
                        ) AS ServiceMonth,
                        CASE 
                            WHEN a.Step5Meet=5 THEN 'Outstanding'
                            WHEN a.Step5Meet=4 THEN 'Very Good'
                            WHEN a.Step5Meet=3 THEN 'Good'
                            WHEN a.Step5Meet=2 THEN 'Needs improvement'
                            WHEN a.Step5Meet=1 THEN 'Unsatisfactory'
                        END AS Appraisalating,
                        CASE 
                            WHEN a.FinalSubmit='Y' THEN 'Complete'
                            ELSE 'Incomplete'
                        END AS AppraiseeStatus,
                        CASE 
                            WHEN a.MeetAndCommentFlag='Y' THEN 'Complete'
                            ELSE 'Incomplete'
                        END AS AppraiserStatus
                    FROM AXPVINSUM.DBO.AppraisalNew a
                    JOIN VinsumHRMS.dbo.Hrm_Employee b ON a.emplid=b.emplid
                    JOIN VinsumHRMS.dbo.HRM_JOB_DATA c ON a.emplid=c.emplid
                    JOIN VinsumHRMS.dbo.HRM_DEPARTMENT d ON c.DEPT_CODE=d.Dept_Code
                    JOIN Branch_Master e ON c.BRANCH_CODE=e.Branch_Code
                    JOIN VinsumHRMS.dbo.Hrm_Employee f ON b.SUPERVISOR_ID=f.EMPLID
                    WHERE b.DATE_OF_JOINING < @joinDate
                    ORDER BY 1,2
                """;
                }

                var data = await _context.Database
                    .SqlQueryRaw<AppraisalReportNewDto>(
                        sql,
                        new SqlParameter("@joinDate", request.JoinDate)
                    )
                    .ToListAsync(cancellationToken);

                if (data.Count == 0)
                {
                    return new ApiResponseDto<List<AppraisalReportNewDto>>
                    {
                        Success = false,
                        Message = "Validation : No Data Found To Export !"
                    };
                }

                return new ApiResponseDto<List<AppraisalReportNewDto>>
                {
                    Success = true,
                    Data = data
                };
            }
            catch (Exception ex)
            {
                var msg = ex.Message
                    .Replace("'", "")
                    .Replace("\"", "'")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");

                return new ApiResponseDto<List<AppraisalReportNewDto>>
                {
                    Success = false,
                    Message = msg
                };
            }
        }
    }
}
