using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class ExportAppraisalReportQueryHandler : IRequestHandler<ExportAppraisalReportQuery, ApiResponseDto<List<AppraisalReportDto>>>
    {
        private readonly ERPContext _context;

        public ExportAppraisalReportQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<AppraisalReportDto>>> Handle(
            ExportAppraisalReportQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var sql = """
                SELECT 
                    bm.new_zone            AS Zone,
                    jd.branch_code         AS Branch_Code,
                    EM.USERNAME            AS SupervisorName,
                    a.EmplID,
                    CONCAT(
                        b.FIRST_NAME,' ',
                        b.MIDDLE_NAME,' ',
                        b.LAST_NAME
                    )                      AS EmpName,
                    FORMAT(b.DATE_OF_JOINING,'dd-MMM-yyyy') AS DOJ,
                    CONCAT(
                        DATEDIFF(month,b.DATE_OF_JOINING,'31mar2023'),
                        ' Mnth'
                    ) AS ServiceMonth,
                    CASE 
                        WHEN a.Step5Meet=5 THEN 'Outstanding'
                        WHEN a.Step5Meet=4 THEN 'Very Good'
                        WHEN a.Step5Meet=3 THEN 'Good'
                        WHEN a.Step5Meet=2 THEN 'Needs improvement'
                        WHEN a.Step5Meet=1 THEN 'Unsatisfactory'
                    END AS AppraisalRating,
                    a.Step5Comment  AS Comments,
                    a.Step4Comment  AS ReviewweRemarks,
                    ''              AS Amount
                FROM AXPVINSUM.DBO.AppraisalNew A
                JOIN VinsumHRMS.dbo.Hrm_Employee b 
                    ON a.emplid = b.emplid
                JOIN vinsumhrms..HRM_JOB_DATA JD 
                    ON JD.EMPLID = A.EMPLID
                JOIN branch_master bm 
                    ON jd.branch_code = bm.branch_code
                JOIN AxpVinsum..EMPLOYEEMASTER EM 
                    ON b.SUPERVISOR_ID = EM.EMPLID
                WHERE b.HR_STATUS = 'ACTIVE'
                  AND CAST(b.DATE_OF_JOINING AS DATE) <= '30SEP2022'
                ORDER BY 1,2,3,5
            """;

                var data = await _context.Database
                    .SqlQueryRaw<AppraisalReportDto>(sql)
                    .ToListAsync(cancellationToken);

                if (data.Count == 0)
                {
                    return new ApiResponseDto<List<AppraisalReportDto>>
                    {
                        Success = false,
                        Message = "Validation : No Data Found To Export !",
                        Data = null
                    };
                }

                return new ApiResponseDto<List<AppraisalReportDto>>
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

                return new ApiResponseDto<List<AppraisalReportDto>>
                {
                    Success = false,
                    Message = msg,
                    Data = null
                };
            }
        }
    }
}
