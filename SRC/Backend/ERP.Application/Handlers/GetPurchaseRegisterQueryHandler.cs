using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetPurchaseRegisterQueryHandler : IRequestHandler<GetPurchaseRegisterQuery,ApiResponseDto<List<PurchaseRegisterDto>>>
    {
        private readonly ERPContext _context;

        public GetPurchaseRegisterQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<PurchaseRegisterDto>>> Handle(
            GetPurchaseRegisterQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                var sql = """
                SELECT
                    CAST(LB.INVOICE_NO AS varchar(50)) AS INVOICE_NO,
                    CONVERT(varchar, LB.INVOICE_DATE, 106) AS INVOICE_DATE,
                    '' AS ORIGIN,
                    '' AS DESTINATION,
                    CONVERT(varchar, LB.LIABILITY_DATE, 106) AS ENTRY_DATE,
                    SH.SUPPLIER_NAME,
                    SH.GST_NO,
                    SUBSTRING(SH.GST_NO,1,2) AS Register_State_Code,
                    (SELECT stateName 
                     FROM statemaster sm 
                     WHERE sm.stateno = SUBSTRING(SH.GST_NO,1,2)
                    ) AS State_of_Registration,
                    CASE 
                        WHEN SH.supplier_catagory='R' 
                        THEN 'Register' ELSE 'Unregister' 
                    END AS Registration_Status,
                    CAST(LB.BRANCH_CODE AS varchar(20)) AS City_of_Service,
                    CAST(LB.INVOICE_AMOUNT AS varchar(50)) AS INVOICE_AMOUNT,
                    CASE 
                        WHEN LB.CGST IS NULL OR LB.SGST IS NULL OR LB.IGST IS NULL
                        THEN 'Not Applicable'
                        ELSE 'APPLICABLE'
                    END AS GST_Status,
                    CAST(LB.CGST AS varchar(50)) AS CGST,
                    CAST(LB.SGST AS varchar(50)) AS SGST,
                    CAST(LB.IGST AS varchar(50)) AS IGST,
                    CAST(LB.TDS_AMOUNT AS varchar(50)) AS TDS_Payable,
                    CAST(LB.APP_TOTAL_AMOUNT AS varchar(50)) AS TOTAL_AMOUNT,
                    'Purchase' AS Voucher_Type,
                    (SELECT FGA.GL_ACCOUNT_CODE + '-' + FGA.GL_ACCOUNT_DESC
                     FROM FIN_GL_ACCOUNTS FGA
                     WHERE FGA.GL_ACCOUNT_CODE = LB.LIABILITY_ACCOUNT
                    ) AS Ledger_Name,
                    LB.NARRATION
                FROM fin_liability_lines LB
                JOIN fin_supplier_headers SH
                  ON LB.supplier_id = SH.SUPPLIER_ID
                 AND LB.BRANCH_CODE = SH.BRANCH_CODE
                 AND LB.cost_code_type = SH.supplier_type
                WHERE
                    LB.INVOICE_DATE BETWEEN @fromDate AND @toDate
                    AND SH.ACTIVE_STATE = 'ACTIVE'
                    AND LB.DOC_STATUS = 'APPROVED'
                    AND LB.liability_account NOT IN ('20208','20097G')

                UNION ALL

                SELECT
                    CAST(LB.Doc_ref AS varchar(50)) AS INVOICE_NO,
                    CONVERT(varchar, LB.Doc_date, 106) AS INVOICE_DATE,
                    (SELECT ORIGIN FROM TCS_ENTRY TCS WHERE TCS.TCS_NO = LB.DOC_REF) AS ORIGIN,
                    (SELECT DESTINATION FROM TCS_ENTRY TCS WHERE TCS.TCS_NO = LB.DOC_REF) AS DESTINATION,
                    CONVERT(varchar, LB.APPROVAL_DATE, 106) AS ENTRY_DATE,
                    LB.COST_CODE_DESC AS SUPPLIER_NAME,
                    NULL AS GST_NO,
                    NULL AS Register_State_Code,
                    NULL AS State_of_Registration,
                    NULL AS Registration_Status,
                    NULL AS City_of_Service,
                    CAST(LB.debit_amount AS varchar(50)) AS INVOICE_AMOUNT,
                    CASE 
                        WHEN LB.CGST IS NULL OR LB.SGST IS NULL OR LB.IGST IS NULL
                        THEN 'Not Applicable'
                        ELSE 'APPLICABLE'
                    END AS GST_Status,
                    CAST(LB.CGST AS varchar(50)) AS CGST,
                    CAST(LB.SGST AS varchar(50)) AS SGST,
                    CAST(LB.IGST AS varchar(50)) AS IGST,
                    '0' AS TDS_Payable,
                    CAST(LB.debit_amount AS varchar(50)) AS TOTAL_AMOUNT,
                    'Purchase' AS Voucher_Type,
                    (SELECT FGA.GL_ACCOUNT_CODE + '-' + FGA.GL_ACCOUNT_DESC
                     FROM FIN_GL_ACCOUNTS FGA
                     WHERE FGA.GL_ACCOUNT_CODE = LB.Account_code
                    ) AS Ledger_Name,
                    LB.NARRATION
                FROM fin_gl_trans_lines LB
                WHERE
                    LB.Doc_date BETWEEN @fromDate AND @toDate
                    AND LB.DOC_STATUS = 'APPROVED'
                    AND LB.Doc_type = 'LBTCS'
                    AND LB.account_code = '60132R'
            """;

                var data = await _context.Database
                    .SqlQueryRaw<PurchaseRegisterDto>(
                        sql,
                        new SqlParameter("@fromDate", request.FromDate),
                        new SqlParameter("@toDate", request.ToDate)
                    )
                    .ToListAsync(cancellationToken);

                if (data.Count == 0)
                {
                    return new ApiResponseDto<List<PurchaseRegisterDto>>
                    {
                        Success = false,
                        Message = "Error : No data found !"
                    };
                }

                return new ApiResponseDto<List<PurchaseRegisterDto>>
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

                return new ApiResponseDto<List<PurchaseRegisterDto>>
                {
                    Success = false,
                    Message = msg
                };
            }
        }
    }
}
