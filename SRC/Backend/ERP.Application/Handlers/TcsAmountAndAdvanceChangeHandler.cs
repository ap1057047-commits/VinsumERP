using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    internal class TcsAmountAndAdvanceChangeHandler : IRequestHandler<GetTcsFinancialDataQuery, TcsFinancialDataResponse>,
        IRequestHandler<TcsAmountAndAdvanceChangeCommand, CommonResponse>
    {
        private readonly ERPContext _context;

        public TcsAmountAndAdvanceChangeHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<TcsFinancialDataResponse> Handle(GetTcsFinancialDataQuery request, CancellationToken cancellationToken)
        {

            try
            {
                TcsFinancialDataResponse response = new TcsFinancialDataResponse();


                var sql = $"SELECT count(1) AS Count FROM TCS_ENTRY TCS WHERE TCS.TCS_NO= @TCSNumber AND STATUS='OPEN' AND NOT EXISTS (SELECT 'X' FROM TCSPAYMENTDETAIL DTL WHERE TCS.TCS_NO=DTL.TCS_NO) AND NOT EXISTS (SELECT 'X' FROM FIN_GL_TRANS_LINES PAY WHERE PAY.DOC_REF=CAST(TCS.TCS_NO AS VARCHAR) AND DOC_TYPE IN ('TCSPRE','TCSPAY')) AND NOT EXISTS (SELECT 'X' FROM TCS_FREIGHT_FREAKUP FRK WHERE FRK.TCS_NO=TCS.TCS_NO) AND (EXISTS (SELECT 'X' FROM MNFHEADER B WHERE CAST(TCS.TCS_NO AS VARCHAR)=B.REFNO) OR EXISTS (SELECT 'X' FROM TCS_CHALLAN_DETAIL B WHERE CAST(TCS.TCS_NO AS VARCHAR)=B.REFNO))";


                var x = await _context.Database
                .SqlQueryRaw<RecordCount>(sql, new SqlParameter("@TCSNumber", request.TcsNumber))
                .ToListAsync(cancellationToken);
                if (x != null && x.First().Count > 0)
                {
 

                    sql = @"SELECT FINANCIAL_YEAR AS FinancialYear,BRANCH_CODE AS BranchCode,LIABILITY_ID AS LiabilityId,format(LIABILITY_DATE,'dd/MMM/yyyy')   AS LiabilityDate,LIABILITY_TYPE AS LiabilityType,SUPPLIER_ID AS SupplierId,LIABILITY_REF_NO AS LiabilityRefNo,
                    format(LIABILITY_REF_Date,'dd/MMM/yyyy')   AS LiabilityRefDate,INVOICE_REF_NO AS InvoiceRefNo,format(INVOICE_REF_Date,'dd/MMM/yyyy')   AS InvoiceRefDate,TOTAL_INVOICE_AMOUNT AS TotalInvoiceAmount,TOTAL_DEDUCTION AS TotalDeduction,TOTAL_STAX_AMOUNT AS TotalStaxAmount,TOTAL_TDS_AMOUNT AS TotalTdsAmount,TOTAL_OTHER_AMOUNT AS TotalOtherAmount,SERVICE_TYPE AS ServiceType,TDS_REFERENCE AS TdsReference,TDS_Rate AS TdsRate,KKCESS AS Kkcess,SBCESS AS Sbcess,PREPAY_ALLOWED AS PrepayAllowed,MAX_PREPAY_AMOUNT AS MaxPrepayAmount,PAYMENT_BRANCH AS PaymentBranch,PAYMENT_FLAG AS PaymentFlag,
                    format(PAYMENT_DATE,'dd/MMM/yyyy')   AS PaymentDate,PAID_TO AS PaidTo,PAYMENT_AMOUNT AS PaymentAmount,DOC_NO AS DocNo,format(DOC_DATE,'dd/MMM/yyyy')   AS DocDate,DAY_BOOK_ID AS DayBookId,DAY_BOOK_BRANCH AS DayBookBranch,format(DAY_BOOK_DATE,'dd/MMM/yyyy')   AS DayBookDate,CBS_NO AS CbsNo, 
                    format(CBS_FROM_DATE,'dd/MMM/yyyy')    AS CbsFromDate, format(CBS_TO_DATE,'dd/MMM/yyyy')     AS CbsToDate,LIABILITY_APPROVED_BY AS LiabilityApprovedBy,format(LIABILITY_APPROVED_DATE,'dd/MMM/yyyy') AS LiabilityApprovedDate,DOC_STATUS AS DocStatus,ADMIN_REMARKS AS AdminRemarks,ENTRY_BY AS EntryBy,
                    format(ENTRY_DATE,'dd/MMM/yyyy')  AS EntryDate,UPDATE_BY AS UpdateBy,format(UPDATE_DATE,'dd/MMM/yyyy')   AS UpdateDate,CGST AS Cgst,SGST AS Sgst,IGST AS Igst,Reverse_GST AS ReverseGst,TOTAL_AMOUNT AS TotalAmount,Liability_Account AS LiabilityAccount 
                    FROM FIN_LIABILITY_HEADERS WHERE INVOICE_REF_NO=@TCSNumber AND ISNULL(PAYMENT_FLAG,'UNPAID')='UNPAID' ;";
 
                    var finLiabilityHdr = await _context.Database
                    .SqlQueryRaw<FinLiabilityHeaderDto>(sql, new SqlParameter("@TCSNumber", request.TcsNumber))
                    .ToListAsync(cancellationToken);
                    response.FinLiabilityHeader = finLiabilityHdr;

                    sql = @"SELECT FINANCIAL_YEAR AS FinancialYear,BRANCH_CODE AS BranchCode,LIABILITY_ID AS LiabilityId,format(LIABILITY_date,'dd/MMM/yyyy') AS LiabilityDate,LIABILITY_TYPE AS LiabilityType,SUPPLIER_ID AS SupplierId,LIABILITY_REF_NO AS LiabilityRefNo, format(LIABILITY_REF_date,'dd/MMM/yyyy') AS LiabilityRefDate,INVOICE_REF_NO AS InvoiceRefNo, format(INVOICE_REF_date,'dd/MMM/yyyy') AS InvoiceRefDate,INVOICE_NO AS InvoiceNo, format(INVOICE_date,'dd/MMM/yyyy') AS InvoiceDate,LIABILITY_SR AS LiabilitySr,INVOICE_AMOUNT AS InvoiceAmount,STAX_AMOUNT AS StaxAmount,TDS_AMOUNT AS TdsAmount,OTHER_TAX_AMOUNT AS OtherTaxAmount,NARRATION AS Narration,DEDUCTION AS Deduction,TOTAL_AMOUNT AS TotalAmount,INVOICE_PREPAY_ALLOWED AS InvoicePrepayAllowed,INVOICE_PREPAY_AMT AS InvoicePrepayAmt,APP_INVOICE_AMOUNT AS AppInvoiceAmount,APP_STAX_AMOUNT AS AppStaxAmount,KKCESS AS Kkcess,SBCESS AS Sbcess,APP_TDS_AMOUNT AS AppTdsAmount,APP_OTHER_TAX_AMOUNT AS AppOtherTaxAmount,APP_DEDUCTION AS AppDeduction,APP_TOTAL_AMOUNT AS AppTotalAmount,APPROVED_BY AS ApprovedBy, format(APPROVED_date,'dd/MMM/yyyy') AS ApprovedDate,LIABILITY_ACCOUNT AS LiabilityAccount,PAYMENT_FLAG AS PaymentFlag, format(PAYMENT_date,'dd/MMM/yyyy') AS PaymentDate,PAYMENT_AMOUNT AS PaymentAmount,DOC_NO AS DocNo, format(DOC_date,'dd/MMM/yyyy') AS DocDate,DAY_BOOK_ID AS DayBookId, format(DAT_BOOK_date,'dd/MMM/yyyy') AS DatBookDate,CBS_NO AS CbsNo, format(CBS_FROM_date,'dd/MMM/yyyy') AS CbsFromDate, format(CBS_TO_date,'dd/MMM/yyyy') AS CbsToDate,CBS_SR_NO AS CbsSrNo,DOC_STATUS AS DocStatus,ADMIN_REMARKS AS AdminRemarks,ENTRY_BY AS EntryBy, format(ENTRY_date,'dd/MMM/yyyy') AS EntryDate,UPDATE_BY AS UpdateBy, format(UPDATE_date,'dd/MMM/yyyy') AS UpdateDate,liability_exp_ref AS LiabilityExpRef,PREPAY_PAID_AMOUNT AS PrepayPaidAmount,PRE_PAYMENT_STATUS AS PrePaymentStatus,CGST AS Cgst,SGST AS Sgst,IGST AS Igst,cost_code AS CostCode,cost_code_desc AS CostCodeDesc,cost_center_id AS CostCenterId,Reverse_GST AS ReverseGst,cost_code_type AS CostCodeType,cost_code_branch AS CostCodeBranch,CGST_AccountCode AS CgstAccountCode,SGST_AccountCode AS SgstAccountCode,IGST_AccountCode AS IgstAccountCode
                    FROM FIN_LIABILITY_LINES WHERE INVOICE_NO=@TCSNumber AND ISNULL(PAYMENT_FLAG,'UNPAID')='UNPAID';";

                    var finLiabilityline = await _context.Database
                    .SqlQueryRaw<FinLiabilityLineDto>(sql, new SqlParameter("@TCSNumber", request.TcsNumber))
                    .ToListAsync(cancellationToken);

                    response.FinLiabilityLines = finLiabilityline;


                    sql = @"SELECT  FINANCIAL_YEAR AS FinancialYear,BRANCH_CODE AS BranchCode,DOC_TYPE AS DocType, format(DOC_date,'dd/MMM/yyyy') AS DocDate,DOC_NO AS DocNo,DOC_MONTH AS DocMonth,DOC_REF AS DocRef,DOC_SERIAL_NO AS DocSerialNo,PAY_MODE AS PayMode,BANK_ACCOUNT_CODE AS BankAccountCode,BANK_ACCOUNT_NO AS BankAccountNo,chq_ref_no AS ChqRefNo, format(chq_ref_date,'dd/MMM/yyyy') AS ChqRefDate,ACCOUNT_CODE AS AccountCode,ACCOUNTING_REF AS AccountingRef,PAID_RECEIVED_FROM AS PaidReceivedFrom,SUB_LEDGER_CODE AS SubLedgerCode,DEBIT_AMOUNT AS DebitAmount,CREDIT_AMOUNT AS CreditAmount,APP_EXP_INCOME_AMOUNT AS AppExpIncomeAmount,NARRATION AS Narration,CBS_NO AS CbsNo, format(CBS_FROM_date,'dd/MMM/yyyy') AS CbsFromDate, format(CBS_TO_date,'dd/MMM/yyyy') AS CbsToDate,CBS_SERIAL_NO AS CbsSerialNo, format(PAY_date,'dd/MMM/yyyy') AS PayDate,APPROVED_BY AS ApprovedBy,APPROVAL_FLAG AS ApprovalFlag, format(APPROVAL_date,'dd/MMM/yyyy') AS ApprovalDate,CERTIFIED_BY AS CertifiedBy,CERTIFIED_FLAG AS CertifiedFlag, format(CERTIFIED_date,'dd/MMM/yyyy') AS CertifiedDate,ENTRY_BY AS EntryBy, format(ENTRY_date,'dd/MMM/yyyy') AS EntryDate,UPDATE_BY AS UpdateBy, format(UPDATE_date,'dd/MMM/yyyy') AS UpdateDate,ADMIN_REMARKS AS AdminRemarks,DOC_STATUS AS DocStatus,DAYBOOK_ID AS DaybookId, format(DAYBOOK_FROM_date,'dd/MMM/yyyy') AS DaybookFromDate,DAYBOOKS_TODATE AS DaybooksTodate,CGST AS Cgst,SGST AS Sgst,IGST AS Igst,cost_code AS CostCode,cost_code_desc AS CostCodeDesc,cost_center_id AS CostCenterId,INDICATOR AS Indicator,cost_code_type AS CostCodeType,cost_code_branch AS CostCodeBranch,pay_type AS PayType
                    FROM FIN_GL_TRANS_LINES WHERE DOC_REF=@TCSNumber  AND DOC_TYPE='LBTCS';";

                    var finGLline = await _context.Database
                    .SqlQueryRaw<FinGlTransLineDto>(sql, new SqlParameter("@TCSNumber", request.TcsNumber))
                    .ToListAsync(cancellationToken);
                    response.FinGlLines = finGLline;

                    sql = @"SELECT  FINANCIAL_YEAR AS FinancialYear,BRANCH_CODE AS BranchCode,DOC_TYPE AS DocType, format(DOC_date,'dd/MMM/yyyy') AS DocDate,DOC_NO AS DocNo,DOC_MONTH AS DocMonth,DOC_REF AS DocRef,PAY_MODE AS PayMode,PAID_RECEIVED_FROM AS PaidReceivedFrom,CBS_NO AS CbsNo, format(CBS_FROM_date,'dd/MMM/yyyy') AS CbsFromDate, format(CBS_TO_date,'dd/MMM/yyyy') AS CbsToDate, format(PAY_date,'dd/MMM/yyyy') AS PayDate,EXP_INCOME_AMOUNT AS ExpIncomeAmount,APP_EXP_INCOME_AMOUNT AS AppExpIncomeAmount,TOTAL_TAXES AS TotalTaxes,APP_TOTAL_TAXES AS AppTotalTaxes,APPROVED_BY AS ApprovedBy,APPROVAL_FLAG AS ApprovalFlag, format(APPROVAL_date,'dd/MMM/yyyy') AS ApprovalDate,CERTIFIED_BY AS CertifiedBy,CERTIFIED_FLAG AS CertifiedFlag, format(CERTIFIED_date,'dd/MMM/yyyy') AS CertifiedDate,CHEQUE_REF_NO AS ChequeRefNo, format(CHEQUE_REF_date,'dd/MMM/yyyy') AS ChequeRefDate,BANK_ACCOUNT_CODE AS BankAccountCode,BANK_ACCOUNT_NO AS BankAccountNo,PAN_NO AS PanNo,PAY_TO_BANK AS PayToBank,PAY_TO_BANK_ACCOUNT_NO AS PayToBankAccountNo,PAY_TO_IFSC_CODE AS PayToIfscCode, format(PAYMENT_date,'dd/MMM/yyyy') AS PaymentDate, format(PAYMENY_REALISE_date,'dd/MMM/yyyy') AS PaymenyRealiseDate,DAYBOOK_ID AS DaybookId, format(DAYBOOK_FROM_date,'dd/MMM/yyyy') AS DaybookFromDate,DAYBOOKS_TODATE AS DaybooksTodate,ENTRY_BY AS EntryBy, format(ENTRY_date,'dd/MMM/yyyy') AS EntryDate,ADMIN_REMARKS AS AdminRemarks,DOC_STATUS AS DocStatus,UPDATE_BY AS UpdateBy, format(UPDATE_date,'dd/MMM/yyyy') AS UpdateDate,CGST AS Cgst,SGST AS Sgst,IGST AS Igst,pay_type AS PayType
                    FROM FIN_GL_TRANS_HEADERS WHERE DOC_REF=@TCSNumber  AND DOC_TYPE='LBTCS';";
                    var finGLhdr = await _context.Database
                   .SqlQueryRaw<FinGlTransHeaderDto>(sql, new SqlParameter("@TCSNumber", request.TcsNumber))
                   .ToListAsync(cancellationToken);
                    response.FinGlHeaders = finGLhdr;

                }
                return response;
            }
            catch (Exception ex)
            {
                throw ex;
            }
           
        }


        public async Task<CommonResponse> Handle(TcsAmountAndAdvanceChangeCommand request, CancellationToken cancellationToken)
        {

            CommonResponse response = new CommonResponse();

            try
            {

                using (var conn = _context.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "sp_TcsAmountAndAdvanceUpdate";

                    cmd.Parameters.Add(new SqlParameter("@TCSNo", request.TCSNo));
                    cmd.Parameters.Add(new SqlParameter("@NewTotal", request.NewTotal));
                    cmd.Parameters.Add(new SqlParameter("@NewAdvance", request.NewAdvance));
                    cmd.Parameters.Add(new SqlParameter("@UserCode", request.UserCode));
                    await conn.OpenAsync(cancellationToken);
                 
                    // Executes the SP and checks if the 'Success' column returned 1
                    var result = await cmd.ExecuteScalarAsync(cancellationToken);

                    response.IsSuccess = Convert.ToBoolean(result);
                    response.Message = "TCS Details Updated Successfully";
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
             
        }


    }
}