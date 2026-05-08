using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetBanksHandler : IRequestHandler<GetBanksQuery, List<BankOption>>
    {
        private readonly ERPContext _context;

        public GetBanksHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<BankOption>> Handle(GetBanksQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                var list = new List<BankOption>();
                var sql = "SELECT CAST(GL_ACCOUNT_CODE AS VARCHAR)+' > '+GL_ACCOUNT_DESC TEXT,GL_ACCOUNT_CODE VAL FROM FIN_GL_ACCOUNTS WHERE GL_ACCOUNT_TYPE='BANK' AND ACTIVE_STATUS='ACTIVE'";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var rdr = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await rdr.ReadAsync(cancellationToken))
                        {
                            list.Add(new BankOption
                            {
                                Label = rdr["TEXT"]?.ToString(),
                                Value = rdr["VAL"]?.ToString()
                            });
                        }
                    }
                }
                return list;
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetAccountsHandler : IRequestHandler<GetAccountsQuery, List<string>>
    {
        private readonly ERPContext _context;

        public GetAccountsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                if (string.IsNullOrEmpty(request.BankCode)) return new List<string>();

                var list = new List<string>();
                var sql = "SELECT BANK_ACCOUNT_NO FROM FIN_BANK_ACCOUNT WHERE BANK_ACCOUNT_CODE = @code AND STATUS IN ('ACTIVE','ENABLE') ORDER BY 1";

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.Add(new SqlParameter("@code", request.BankCode));

                    using (var rdr = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await rdr.ReadAsync(cancellationToken))
                        {
                            list.Add(rdr[0]?.ToString());
                        }
                    }
                }
                return list;
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }

    public class GetReportTypesHandler : IRequestHandler<GetReportTypesQuery, List<ReportTypeOption>>
    {
        private readonly ERPContext _context;

        public GetReportTypesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<ReportTypeOption>> Handle(GetReportTypesQuery request, CancellationToken cancellationToken)
        {
            await Task.CompletedTask; // Synchronous logic

            // Legacy app used a hardcoded mapping depending on bank code.
            var list = new List<ReportTypeOption>();
            if (request.BankCode == "10067M")
            {
                list.Add(new ReportTypeOption { Label = "With In Bank", Value = "WIB" });
                list.Add(new ReportTypeOption { Label = "Other", Value = "OTHER" });
                list.Add(new ReportTypeOption { Label = "Fund Transfer", Value = "FUND" });
                list.Add(new ReportTypeOption { Label = "TCS", Value = "TCS" });
                list.Add(new ReportTypeOption { Label = "Non TCS", Value = "NTCS" });
            }
            // default fallback
            if (list.Count == 0)
            {
                list.Add(new ReportTypeOption { Label = "With In Bank", Value = "WIB" });
                list.Add(new ReportTypeOption { Label = "Other", Value = "OTHER" });
                list.Add(new ReportTypeOption { Label = "Fund Transfer", Value = "FUND" });
                list.Add(new ReportTypeOption { Label = "TCS", Value = "TCS" });
                list.Add(new ReportTypeOption { Label = "Non TCS", Value = "NTCS" });
            }
            return list;
        }
    }

    public class GetAccountDetailDataHandler : IRequestHandler<GetAccountDetailDataQuery, AccountDetailReportResponse>
    {
        private readonly ERPContext _context;

        public GetAccountDetailDataHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<AccountDetailReportResponse> Handle(GetAccountDetailDataQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                string query = "";
                switch ((request.ReportType ?? "").ToUpper())
                {
                    case "WIB":
                        query = @"WITH DETAIL AS 
                    (SELECT DISTINCT A.BANK_ACCOUNT_NO,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.BROKER_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.BROKER_NAME 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.SUPPLIER_NAME END VENDOR_NAME,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.Account_no
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.account
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.Account_no
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.account 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.account_no END VENDOR_ACCOUNT,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_MOBILE
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.MOBILE_NO
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_MOBILE
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.MOBILE_NO END VENDOR_MOBILE,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_EMAIL
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.EMAIL_ID
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_EMAIL
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.EMAIL_ID END VENDOR_EMAIL,
                    A.NARRATION,A.DOC_NO,A.BRANCH_CODE,
                    CREDIT_AMOUNT AMT
                    ,CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4) 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4) 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4) 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4) END BANK_NAME
                    ,A.APPROVED_BY
                    FROM FIN_GL_TRANS_LINES A 
                    LEFT JOIN TCS_ENTRY TCS ON (A.DOC_REF=CAST(TCS.TCS_NO AS VARCHAR))
                    LEFT JOIN VENDOR_MASTER VM ON (TCS.VENDERCODE=VM.VENDOR_CODE)
                    LEFT JOIN MARKET_VEHICLE_REQUEST MVR ON (TCS.REQUIREMENT_NO=MVR.REQUEST_NO AND MVR.REQUEST_STATUS='APPROVED')
                    LEFT JOIN BROKER_MASTER BM ON (MVR.BROKER_CODE=BM.BROKER_CODE)
                    LEFT JOIN TCSPAYMENTDETAIL DTL ON (A.DOC_REF=CAST(DTL.DOC_REF AS VARCHAR))
                    LEFT JOIN TCS_ENTRY TCS1 ON (DTL.TCS_NO=TCS1.TCS_NO)
                    LEFT JOIN VENDOR_MASTER VM1 ON (TCS1.VENDERCODE=VM1.VENDOR_CODE)
                    LEFT JOIN MARKET_VEHICLE_REQUEST MVR1 ON (TCS1.REQUIREMENT_NO=MVR1.REQUEST_NO AND MVR1.REQUEST_STATUS='APPROVED')
                    LEFT JOIN BROKER_MASTER BM1 ON (MVR1.BROKER_CODE=BM1.BROKER_CODE)
                    LEFT JOIN FIN_SUPPLIER_HEADERS SM ON (A.COST_CODE=SM.SUPPLIER_ID AND A.cost_code_type=SM.SUPPLIER_TYPE AND A.BRANCH_CODE=SM.BRANCH_CODE)
                    WHERE A.DOC_DATE='{0}' AND A.BANK_ACCOUNT_NO='{1}' AND A.DOC_STATUS='APPROVED' AND A.CREDIT_AMOUNT>0 AND A.DOC_TYPE NOT LIKE 'LB%' 
                    AND 1=CASE WHEN LEFT(LTRIM(A.ACCOUNTING_REF),4)=CASE WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4)
                    WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4)
                    WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4)
                    WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4)
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN LEFT(LTRIM(SM.BANK_NAME),4) END
                     THEN 1 ELSE 0 END
                    ) SELECT '{2}' PAY_TYPE,'' IFSC_CODE,D.BANK_ACCOUNT_NO,CAST(D.VENDOR_ACCOUNT AS VARCHAR) VENDOR_ACCOUNT,D.VENDOR_NAME,D.AMT AMT,'V NO '+CAST(D.DOC_NO AS VARCHAR)+' '+D.BRANCH_CODE VOUCHER ,D.NARRATION,D.VENDOR_MOBILE,D.VENDOR_EMAIL,D.APPROVED_BY  
                    FROM DETAIL D
                    ORDER BY 3";
                        break;
                    case "OTHER":
                        query = @"WITH DETAIL AS 
                    (SELECT DISTINCT A.BANK_ACCOUNT_NO,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.BROKER_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.BROKER_NAME 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.SUPPLIER_NAME END VENDOR_NAME,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.Account_no
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.account
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.Account_no
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.account 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.account_no END VENDOR_ACCOUNT,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_MOBILE
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.MOBILE_NO
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_MOBILE
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.MOBILE_NO END VENDOR_MOBILE,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_EMAIL
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.EMAIL_ID
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_EMAIL
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.EMAIL_ID END VENDOR_EMAIL,
                    A.NARRATION,A.DOC_NO,A.BRANCH_CODE,
                    CREDIT_AMOUNT AMT
                    ,CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.IFSC_code 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.ifsc_code 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.IFSC_code 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.IFSC_code 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.IFSC_CODE END IFSC_CODE
                    ,A.pay_type,A.APPROVED_BY
                    FROM FIN_GL_TRANS_LINES A 
                    LEFT JOIN TCS_ENTRY TCS ON (A.DOC_REF=CAST(TCS.TCS_NO AS VARCHAR))
                    LEFT JOIN VENDOR_MASTER VM ON (TCS.VENDERCODE=VM.VENDOR_CODE)
                    LEFT JOIN MARKET_VEHICLE_REQUEST MVR ON (TCS.REQUIREMENT_NO=MVR.REQUEST_NO AND MVR.REQUEST_STATUS='APPROVED')
                    LEFT JOIN BROKER_MASTER BM ON (MVR.BROKER_CODE=BM.BROKER_CODE)
                    LEFT JOIN TCSPAYMENTDETAIL DTL ON (A.DOC_REF=CAST(DTL.DOC_REF AS VARCHAR))
                    LEFT JOIN TCS_ENTRY TCS1 ON (DTL.TCS_NO=TCS1.TCS_NO)
                    LEFT JOIN VENDOR_MASTER VM1 ON (TCS1.VENDERCODE=VM1.VENDOR_CODE)
                    LEFT JOIN MARKET_VEHICLE_REQUEST MVR1 ON (TCS1.REQUIREMENT_NO=MVR1.REQUEST_NO AND MVR1.REQUEST_STATUS='APPROVED')
                    LEFT JOIN BROKER_MASTER BM1 ON (MVR1.BROKER_CODE=BM1.BROKER_CODE)
                    LEFT JOIN FIN_SUPPLIER_HEADERS SM ON (A.COST_CODE=SM.SUPPLIER_ID AND A.cost_code_type=SM.SUPPLIER_TYPE AND A.BRANCH_CODE=SM.BRANCH_CODE)
                    WHERE A.DOC_DATE='{0}' AND A.BANK_ACCOUNT_NO='{1}' AND A.DOC_STATUS='APPROVED' AND A.CREDIT_AMOUNT>0  AND A.DOC_TYPE NOT LIKE 'LB%'
                    AND 1=CASE WHEN LEFT(LTRIM(A.ACCOUNTING_REF),4)=CASE WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4)
                    WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4)
                    WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4)
                    WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4)
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN LEFT(LTRIM(SM.BANK_NAME),4) END
                     THEN 0 ELSE 1 END
                    ) SELECT CASE WHEN D.PAY_TYPE='N' THEN 'NEFT' WHEN D.PAY_TYPE='R' THEN 'RTGS' WHEN D.PAY_TYPE='I' THEN 'IMPS' WHEN D.PAY_TYPE='C' THEN 'CHEQUE' ELSE 'OTHER' END PAY_TYPE
                    ,D.BANK_ACCOUNT_NO,D.IFSC_CODE,D.VENDOR_ACCOUNT,D.VENDOR_NAME,D.AMT AMT,'V NO '+CAST(D.DOC_NO AS VARCHAR)+' '+D.BRANCH_CODE VOUCHER ,D.NARRATION,D.VENDOR_MOBILE,D.VENDOR_EMAIL,D.APPROVED_BY
                    FROM DETAIL D
                    ORDER BY 5";
                        break;
                    case "FUND":
                        query = @"SELECT 'WIB' PAY_TYPE,A.BANK_ACCOUNT_NO,'' IFSC_CODE,D.BANK_ACCOUNT_NO VENDOR_ACCOUNT,'' VENDOR_NAME,A.CREDIT_AMOUNT AMT,D.BRANCH_CODE+' FUND' VOUCHER,'VO NO '+CAST(A.DOC_NO AS VARCHAR)+' '+D.BRANCH_CODE NARRATION,'' VENDOR_MOBILE,'' VENDOR_EMAIL,A.APPROVED_BY
                    FROM FIN_GL_TRANS_LINES A 
                    JOIN FIN_GL_FUND_TRANSFER B ON (A.DOC_NO=B.DOC_NO AND A.DOC_dATE=B.DOC_DATE AND A.BRANCH_CODE=B.BRANCH_CODE AND A.DOC_TYPE=B.DOC_TYPE AND A.DOC_STATUS=B.DOC_STATUS)
                    JOIN FIN_GL_FUND_TRANSFER C ON (B.SRNUMBER=C.SRNUMBER AND C.DOC_TYPE='FNDREC' AND B.FROM_BRANCH=C.TO_BRANCH AND B.DEBIT_AMOUNT=C.CREDIT_AMOUNT AND B.DOC_STATUS=C.DOC_STATUS AND B.PAY_MODE=C.PAY_MODE)
                    JOIN FIN_GL_TRANS_LINES D ON (C.DOC_NO=D.DOC_NO AND C.DOC_DATE=D.DOC_DATE AND C.BRANCH_CODE=D.BRANCH_CODE AND C.DOC_TYPE=D.DOC_TYPE AND C.DOC_STATUS=D.DOC_STATUS AND D.DEBIT_AMOUNT>0)
                    WHERE A.DOC_DATE='{0}' AND A.DOC_TYPE='FNDTFR' AND A.BANK_ACCOUNT_NO='{1}' AND A.DOC_STATUS='APPROVED' AND A.CREDIT_AMOUNT>0";
                        break;
                    case "TCS":
                    case "NTCS":
                        query = @"WITH DETAIL AS 
                (SELECT DISTINCT A.BANK_ACCOUNT_NO,
                CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_NAME 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.BROKER_NAME 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_NAME
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.BROKER_NAME  
                WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.SUPPLIER_NAME END VENDOR_NAME,
                CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.Account_no 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.account 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.Account_no
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.account  
                WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.account_no END VENDOR_ACCOUNT,
                CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_MOBILE 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.MOBILE_NO 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_MOBILE
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.MOBILE_NO END VENDOR_MOBILE,
                CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_EMAIL 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.EMAIL_ID 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_EMAIL
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.EMAIL_ID END VENDOR_EMAIL,
                A.NARRATION,A.DOC_NO,A.BRANCH_CODE, CREDIT_AMOUNT AMT
                ,CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4) 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4)  
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4)
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4) END BANK_NAME
                ,CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.IFSC_code 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.ifsc_code  
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.IFSC_code 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.IFSC_code 
                WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND SM.SUPPLIER_ID IS NOT NULL THEN SM.IFSC_CODE END IFSC_CODE
                ,A.pay_type,
                CASE WHEN LEFT(LTRIM(A.ACCOUNTING_REF),4)=CASE WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4) WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4) WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4)
                WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4) WHEN SM.SUPPLIER_ID IS NOT NULL THEN LEFT(LTRIM(SM.BANK_NAME),4) END THEN 1 ELSE 0 END TP,A.APPROVED_BY
                FROM FIN_GL_TRANS_LINES A 
                LEFT JOIN TCS_ENTRY TCS ON (A.DOC_REF=CAST(TCS.TCS_NO AS VARCHAR))
                LEFT JOIN VENDOR_MASTER VM ON (TCS.VENDERCODE=VM.VENDOR_CODE)
                LEFT JOIN MARKET_VEHICLE_REQUEST MVR ON (TCS.REQUIREMENT_NO=MVR.REQUEST_NO AND MVR.REQUEST_STATUS='APPROVED')
                LEFT JOIN BROKER_MASTER BM ON (MVR.BROKER_CODE=BM.BROKER_CODE)
                LEFT JOIN TCSPAYMENTDETAIL DTL ON (A.DOC_REF=CAST(DTL.DOC_REF AS VARCHAR))
                LEFT JOIN TCS_ENTRY TCS1 ON (DTL.TCS_NO=TCS1.TCS_NO)
                LEFT JOIN VENDOR_MASTER VM1 ON (TCS1.VENDERCODE=VM1.VENDOR_CODE)
                LEFT JOIN MARKET_VEHICLE_REQUEST MVR1 ON (TCS1.REQUIREMENT_NO=MVR1.REQUEST_NO AND MVR1.REQUEST_STATUS='APPROVED')
                LEFT JOIN BROKER_MASTER BM1 ON (MVR1.BROKER_CODE=BM1.BROKER_CODE)
                LEFT JOIN FIN_SUPPLIER_HEADERS SM ON (A.COST_CODE=SM.SUPPLIER_ID AND A.cost_code_type=SM.SUPPLIER_TYPE AND A.BRANCH_CODE=SM.BRANCH_CODE)
                WHERE A.DOC_DATE='{0}' AND A.BANK_ACCOUNT_NO='{1}' AND A.DOC_STATUS='APPROVED' AND A.CREDIT_AMOUNT>0 AND A.DOC_TYPE NOT LIKE 'LB%' AND A.DOC_TYPE LIKE 'TCS%' AND A.DOC_TYPE NOT LIKE 'FND%'
                ) SELECT CASE WHEN TP=1 THEN 'WIB' ELSE CASE WHEN D.PAY_TYPE='N' THEN 'NEFT' WHEN D.PAY_TYPE='R' THEN 'RTGS' WHEN D.PAY_TYPE='I' THEN 'IMPS' WHEN D.PAY_TYPE='C' THEN 'CHEQUE' ELSE 'OTHER' END END  PAY_TYPE,D.IFSC_CODE IFSC_CODE
                , D.BANK_ACCOUNT_NO,CAST(D.VENDOR_ACCOUNT AS VARCHAR) VENDOR_ACCOUNT,D.VENDOR_NAME,D.AMT AMT,'V NO '+CAST(D.DOC_NO AS VARCHAR)+' '+D.BRANCH_CODE VOUCHER ,D.NARRATION,D.VENDOR_MOBILE,D.VENDOR_EMAIL,D.APPROVED_BY 
                FROM DETAIL D
                ORDER BY 3";
                        break;
                    default:
                        // fallback to WIB
                        query = @"WITH DETAIL AS 
                    (SELECT DISTINCT A.BANK_ACCOUNT_NO,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.BROKER_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_NAME
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.BROKER_NAME 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.SUPPLIER_NAME END VENDOR_NAME,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.Account_no
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.account
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.Account_no
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.account 
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN SM.account_no END VENDOR_ACCOUNT,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_MOBILE
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.MOBILE_NO
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_MOBILE
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.MOBILE_NO END VENDOR_MOBILE,
                    CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN VM.VENDOR_EMAIL
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN BM.EMAIL_ID
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN VM1.VENDOR_EMAIL
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN BM1.EMAIL_ID END VENDOR_EMAIL,
                    A.NARRATION,A.DOC_NO,A.BRANCH_CODE,
                    CREDIT_AMOUNT AMT
                    ,CASE WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4) 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4) 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4) 
                    WHEN A.DOC_TYPE IN ('TCSPAY','TCSPRE') AND DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4) END BANK_NAME
                    ,A.APPROVED_BY
                    FROM FIN_GL_TRANS_LINES A 
                    LEFT JOIN TCS_ENTRY TCS ON (A.DOC_REF=CAST(TCS.TCS_NO AS VARCHAR))
                    LEFT JOIN VENDOR_MASTER VM ON (TCS.VENDERCODE=VM.VENDOR_CODE)
                    LEFT JOIN MARKET_VEHICLE_REQUEST MVR ON (TCS.REQUIREMENT_NO=MVR.REQUEST_NO AND MVR.REQUEST_STATUS='APPROVED')
                    LEFT JOIN BROKER_MASTER BM ON (MVR.BROKER_CODE=BM.BROKER_CODE)
                    LEFT JOIN TCSPAYMENTDETAIL DTL ON (A.DOC_REF=CAST(DTL.DOC_REF AS VARCHAR))
                    LEFT JOIN TCS_ENTRY TCS1 ON (DTL.TCS_NO=TCS1.TCS_NO)
                    LEFT JOIN VENDOR_MASTER VM1 ON (TCS1.VENDERCODE=VM1.VENDOR_CODE)
                    LEFT JOIN MARKET_VEHICLE_REQUEST MVR1 ON (TCS1.REQUIREMENT_NO=MVR1.REQUEST_NO AND MVR1.REQUEST_STATUS='APPROVED')
                    LEFT JOIN BROKER_MASTER BM1 ON (MVR1.BROKER_CODE=BM1.BROKER_CODE)
                    LEFT JOIN FIN_SUPPLIER_HEADERS SM ON (A.COST_CODE=SM.SUPPLIER_ID AND A.cost_code_type=SM.SUPPLIER_TYPE AND A.BRANCH_CODE=SM.BRANCH_CODE)
                    WHERE A.DOC_DATE='{0}' AND A.BANK_ACCOUNT_NO='{1}' AND A.DOC_STATUS='APPROVED' AND A.CREDIT_AMOUNT>0 AND A.DOC_TYPE NOT LIKE 'LB%' 
                    AND 1=CASE WHEN LEFT(LTRIM(A.ACCOUNTING_REF),4)=CASE WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM.BANK_NAME),4)
                    WHEN TCS.TCS_NO IS NOT NULL AND TCS.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM.BANK_NAME),4)
                    WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='VO' THEN LEFT(LTRIM(VM1.BANK_NAME),4)
                    WHEN DTL.TCS_NO IS NOT NULL AND TCS1.VEHICLE_TYPE='MO' THEN LEFT(LTRIM(BM1.BANK_NAME),4)
                    WHEN SM.SUPPLIER_ID IS NOT NULL THEN LEFT(LTRIM(SM.BANK_NAME),4) END
                     THEN 1 ELSE 0 END
                    ) SELECT '{2}' PAY_TYPE,'' IFSC_CODE,D.BANK_ACCOUNT_NO,CAST(D.VENDOR_ACCOUNT AS VARCHAR) VENDOR_ACCOUNT,D.VENDOR_NAME,D.AMT AMT,'V NO '+CAST(D.DOC_NO AS VARCHAR)+' '+D.BRANCH_CODE VOUCHER ,D.NARRATION,D.VENDOR_MOBILE,D.VENDOR_EMAIL,D.APPROVED_BY  
                    FROM DETAIL D
                    ORDER BY 3";
                        break;
                }

                // insert values
                query = string.Format(query, request.Date, request.BankAccount, request.ReportType);

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = query;

                    var dt = new DataTable();
                    using (var adapter = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        adapter.Fill(dt);
                    }

                    var rows = new List<Dictionary<string, object>>();
                    foreach (DataRow r in dt.Rows)
                    {
                        var dict = new Dictionary<string, object>();
                        foreach (DataColumn c in dt.Columns)
                        {
                            dict[c.ColumnName] = r[c.ColumnName];
                        }
                        rows.Add(dict);
                    }

                    return new AccountDetailReportResponse { Rows = rows };
                }
            }
            finally
            {
                if (!wasOpen && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
