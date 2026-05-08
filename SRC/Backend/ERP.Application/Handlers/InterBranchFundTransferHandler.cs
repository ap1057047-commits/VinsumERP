using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Domain.Entities.Current;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class InterBranchFundTransferHandler: IRequestHandler<GetFinancialYearQuery, List<FinancialYearDetails>>,
        IRequestHandler<GetDocumentTypesQuery, List<DocumentTypeDetails>>,
        IRequestHandler<GetBankListQuery, List<BankAccountDetails>>,
        IRequestHandler<InterBranchFundTransferCommand,CommonResponse>,
        IRequestHandler<InterBranchFundTransferUpdateCommand, CommonResponse>
    {
        private readonly ERPContext _context;

        public InterBranchFundTransferHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<FinancialYearDetails>> Handle(GetFinancialYearQuery request, CancellationToken cancellationToken)
        {
            try
            {
                const string sql = @"
            SELECT 
                FINANCIAL_YEAR AS FinancialYear,
                CONVERT(VARCHAR, YEAR_START_DATE, 106) AS StartDate, 
                CONVERT(VARCHAR, YEAR_END_DATE, 106) AS EndDate 
            FROM fin_gl_periods 
            WHERE YEAR_STATUS = 'Open'";


                return await _context.Database
                             .SqlQueryRaw<FinancialYearDetails>(sql)
                             .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }

        public async Task<List<DocumentTypeDetails>> Handle(GetDocumentTypesQuery request, CancellationToken cancellationToken)
        {
            const string sql = @"
            SELECT 
                DOC_DETAILS AS DocDetails, 
                DOC_TYPE AS DocType 
            FROM [GL_DOC_TYPES] 
            WHERE DOC_DETAILS ='FUND TRANSFER'
            AND ISACTIVE = 'Y' 
            ORDER BY 1";

            return await _context.Database
                           .SqlQueryRaw<DocumentTypeDetails>(sql)
                           .ToListAsync(cancellationToken);
        }



        public async Task<List<BankAccountDetails>> Handle(GetBankListQuery request, CancellationToken cancellationToken)
        {
            string sql = string.Empty;

            if (request.payMode.ToUpper() == "BANK")
            {

                sql = @"select A.BANK_ACCOUNT_NO 'BankAccountNumber',A.BANK_ACCOUNT_CODE 'BankAccountCode' ,B.GL_ACCOUNT_CODE +'-'+ B.GL_ACCOUNT_DESC +'-'+A.BANK_ACCOUNT_NO  as 'GL_ACCOUNT_DESC'
                from dbo.FIN_BANK_account a,FIN_GL_ACCOUNTS b
                where  A.BANK_ACCOUNT_CODE=B.GL_ACCOUNT_CODE  AND B.GL_ACCOUNT_TYPE='BANK' AND B.GL_SCHEDULE=103 AND B.GL_GROUP=10301 ORDER BY 1,2";
            }
            else
            {
                sql = @"select null as 'BankAccountNumber',  GL_ACCOUNT_CODE 'BankAccountCode',GL_ACCOUNT_CODE +'-'+ 'NA'+'-'+'NA' as 'GL_ACCOUNT_DESC' 
                               from FIN_GL_ACCOUNTS where GL_ACCOUNT_TYPE='CASH' AND GL_SCHEDULE=102 AND GL_GROUP=10201 
                               ORDER BY 1,2";
            }

            return await _context.Database
                           .SqlQueryRaw<BankAccountDetails>(sql)
                           .ToListAsync(cancellationToken);
        }

        public async Task<CommonResponse> Handle(InterBranchFundTransferCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {
                string FundTransferAccount = "10015O";
                DataTable Dtbl = CreateTable();

                double dr = 0;
                double cr = 0;
                if (request.DocumentType == "FNDTFR")
                {
                    cr = request.Amount;
                    dr = 0;
                }
                else
                {
                    dr = request.Amount;
                    cr = 0;
                }


                Dtbl.Rows.Add(request.FinancialYear, request.BranchCode, request.DocumentType, DateTime.Parse(request.DocumentDate),
                0, int.Parse(DateTime.Parse(request.DocumentDate).ToString("MM")), 1, 1, request.PaymentMode, request.BankAccountCode,
                request.ToBranchCode, null, request.BankAccountCode, request.BankAccountNumber, request.ChequeRefNumber, request.ChequeRefDate,
                dr, cr,
            request.Narration, request.LoginBranch, DateTime.Now,
           request.BranchCode, null, null, null,
            request.ToBranchCode, request.ToBranchCode, null,
            request.BranchCode, 2, request.PayType, null, null, null);

                if (request.DocumentType == "FNDTFR")
                {
                    dr = request.Amount;
                    cr = 0;
                }
                else
                {
                    cr = request.Amount;
                    dr = 0;
                }

                Dtbl.Rows.Add(request.FinancialYear, request.BranchCode, request.DocumentType, DateTime.Parse(request.DocumentDate),
                    0, int.Parse(DateTime.Parse(request.DocumentDate).ToString("MM")), 1, 2, request.PaymentMode, FundTransferAccount,
                    request.ToBranchCode, null, request.BankAccountCode, request.BankAccountNumber, request.ChequeRefNumber, request.ChequeRefDate, dr, cr,
                request.Narration, request.LoginBranch, DateTime.Now, request.ToBranchCode, null, null, null,
                request.ToBranchCode, request.ToBranchCode, null, request.BranchCode, 2, request.PayType, null, null, null);




                using (var conn = _context.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "CreatefundtransferEntry";

                    cmd.Parameters.Add(new SqlParameter("@commandtype", "ENTRY"));

                    var tvpParam = new SqlParameter("@VData", Dtbl);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.VouData_GST_final";
                    cmd.Parameters.Add(tvpParam);

                    cmd.Parameters.Add(new SqlParameter("@DocCategory", "FUND-TRANSFER"));
                    cmd.Parameters.Add(new SqlParameter("@DocStatus", "UNAPPROVED"));
                    cmd.Parameters.Add(new SqlParameter("@AppAmt", ""));
                    cmd.Parameters.Add(new SqlParameter("@AppComment", "NA"));
                    cmd.Parameters.Add(new SqlParameter("@user", request.UserCode));
                    var resultParam = new SqlParameter();
                    resultParam.ParameterName = "@Result";
                    resultParam.SqlDbType = SqlDbType.VarChar;
                    resultParam.Size = 100;
                    resultParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(resultParam);

                    await conn.OpenAsync(cancellationToken);

                    var result = await cmd.ExecuteScalarAsync(cancellationToken);


                    string Res = cmd.Parameters["@Result"].Value.ToString();


                    response.IsSuccess =  true;
                    response.Message = "Inter Branch Fund Transfer Successfully";
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
        }


        public async Task<CommonResponse> Handle(InterBranchFundTransferUpdateCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {


                string str = @"update fin_gl_fund_transfer set bank_account_no= '" + request.BankAccountNumber + "',chq_ref_no='" + request.ChequeRefNumber + "',Narration='" + request.Narration + "' " +
              " where DOC_Type='" + request.DocumentType + "' and Branch_Code = '" + request.BranchCode + "' and DOC_DATE = '" + request.DocumentDate + "' AND FINANCIAL_YEAR='" + request.FinancialYear + "' AND DOC_NO='" + request.DocumentNumber + "'and   doc_status='unapproved'";


                double A = await _context.Database.ExecuteSqlRawAsync(str, cancellationToken);

                if (A > 0)
                {
                    response.IsSuccess = true;
                    response.Message = "Data updated Successfully";
                }
                else
                {
                    response.IsSuccess = false;
                    response.Message = "Document details not found";

                }

            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
        }




        static DataTable CreateTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("FINANCIAL_YEAR", typeof(int));
            dt.Columns.Add("BRANCH_CODE", typeof(string));
            dt.Columns.Add("DOC_TYPE", typeof(string));
            dt.Columns.Add("DOC_DATE", typeof(DateTime));
            dt.Columns.Add("DOC_NO", typeof(int));
            dt.Columns.Add("DOC_MONTH", typeof(int));
            dt.Columns.Add("DOC_REF", typeof(string));
            dt.Columns.Add("DOC_SERIAL_NO", typeof(int));
            dt.Columns.Add("PAY_MODE", typeof(string));
            dt.Columns.Add("ACCOUNT_CODE", typeof(string));
            dt.Columns.Add("SUB_LEDGER_CODE", typeof(string));
            dt.Columns.Add("ACCOUNTING_REF", typeof(string));
            dt.Columns.Add("BANK_ACCOUNT_CODE", typeof(string));
            dt.Columns.Add("BANK_ACCOUNT_NO", typeof(string));
            dt.Columns.Add("chq_ref_no", typeof(string));
            dt.Columns.Add("chq_ref_date", typeof(DateTime));
            dt.Columns.Add("DEBIT_AMOUNT", typeof(float));
            dt.Columns.Add("CREDIT_AMOUNT", typeof(float));
            dt.Columns.Add("NARRATION", typeof(string));
            dt.Columns.Add("ENTRY_BY", typeof(string));
            dt.Columns.Add("ENTRY_DATE", typeof(DateTime));
            dt.Columns.Add("PAID_RECEIVED_FROM", typeof(string));
            dt.Columns.Add("CGST", typeof(float));
            dt.Columns.Add("SGST", typeof(float));
            dt.Columns.Add("IGST", typeof(float));
            dt.Columns.Add("cost_code", typeof(string));
            dt.Columns.Add("cost_code_desc", typeof(string));
            dt.Columns.Add("cost_center_id", typeof(int));
            dt.Columns.Add("cost_code_branch", typeof(string));
            dt.Columns.Add("cost_code_type", typeof(int));
            dt.Columns.Add("PAY_TYPE", typeof(string));
            dt.Columns.Add("DAY_BOOK_ID", typeof(int));
            dt.Columns.Add("DAYBOOK_FROM_DATE", typeof(DateTime));
            dt.Columns.Add("DAYBOOKS_TO_DATE", typeof(DateTime));



            return dt;
        }


        



    }
}
