using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetDailyBusinessReportHandler : IRequestHandler<GetDailyBusinessReportQuery, DailyBusinessReportResponse>
    {
        private readonly ERPContext _context;

        public GetDailyBusinessReportHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DailyBusinessReportResponse> Handle(GetDailyBusinessReportQuery request, CancellationToken cancellationToken)
        {
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync(cancellationToken);

            try
            {
                var html = new StringBuilder();

                // Determine financial year
                int finYearInt = 0;
                var qfy = "SELECT FINANCIAL_YEAR FROM FIN_GL_PERIODS WHERE @toDate BETWEEN YEAR_START_DATE AND YEAR_END_DATE";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = qfy;
                    var param = cmd.CreateParameter();
                    param.ParameterName = "@toDate";
                    param.Value = request.ToDate;
                    cmd.Parameters.Add(param);

                    var r = await cmd.ExecuteScalarAsync(cancellationToken);
                    if (r != null)
                    {
                        var fy = r.ToString();
                        if (fy.Length >= 2 && int.TryParse(fy.Substring(0, 2), out var v)) finYearInt = v;
                    }
                }

                if (finYearInt == 0)
                {
                    throw new InvalidOperationException("Financial year not found for provided toDate");
                }

                // Build where clauses
                var whereOrigin = string.Empty;
                var whereDest = string.Empty;
                var whereBranch = string.Empty;
                var whereBillBranch = string.Empty;

                if (request.Category == "BR" && !string.IsNullOrEmpty(request.Branch) && request.Branch != "ALL")
                {
                    whereOrigin = $" and ORIGIN='{request.Branch}'";
                    whereDest = $" and DELIVERY_BRN='{request.Branch}'";
                    whereBranch = $" and a.branch_code='{request.Branch}'";
                    whereBillBranch = $" AND FTB.BRANCH_CODE='{request.Branch}' ";
                }
                else if (request.Category == "ZN" && !string.IsNullOrEmpty(request.Zone) && request.Zone != "ALL")
                {
                    whereOrigin = $" and ORIGIN IN (SELECT BRANCH_CODE FROM BRANCH_MASTER WHERE ZONE='{request.Zone}' AND ISACTIVE='Y')";
                    whereDest = $" and DELIVERY_BRN IN (SELECT BRANCH_CODE FROM BRANCH_MASTER WHERE ZONE='{request.Zone}' AND ISACTIVE='Y')";
                    whereBranch = $" and a.branch_code IN (SELECT BRANCH_CODE FROM BRANCH_MASTER WHERE ZONE='{request.Zone}' AND ISACTIVE='Y')";
                    whereBillBranch = $" AND FTB.BRANCH_CODE IN(SELECT BRANCH_CODE FROM BRANCH_MASTER WHERE ZONE='{request.Zone}' AND ISACTIVE='Y') ";
                }

                // Booking Branch Wise
                var q1 = $@"SELECT ORIGIN,SUM(CASE WHEN PRODUCT_CODE='AIR' THEN TOTAL_CHARGE ELSE 0 END ) AS AIR_AMT,
                    SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS AIR_WT,
                    SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END ) AS AIR_DKT,
                    SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN TOTAL_CHARGE ELSE 0 END ) AS TRAIN_AMT,
                    SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS TRAIN_WT,
                    SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END ) AS TRAIN_DKT,
                    SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN TOTAL_CHARGE ELSE 0 END ) AS ROAD_AMT,
                    SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) AS ROAD_WT,
                    SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) AS ROAD_DKT,
                    SUM(CASE WHEN PRODUCT_CODE='AIR' THEN TOTAL_CHARGE ELSE 0 END )+
                    SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN TOTAL_CHARGE ELSE 0 END )+
                    SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN TOTAL_CHARGE ELSE 0 END ) AS TOT_AMT,
                    SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END )+
                    SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END )+
                    SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) AS TOT_WT,
                    SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END )+
                    SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END )+
                    SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) TOT_DKT
                    from dwb_data where CAST(dwb_date AS DATE) between '{request.FromDate}' and '{request.ToDate}' and payment_type NOT IN ('CANCEL','FOC')  and product_code<>'WHS' {whereOrigin} group by ORIGIN order by 1";

                var dt1 = await GetDataTableAsync(conn, q1, cancellationToken);
                html.AppendLine(CreateHTMLBBW(dt1, request.Branch, request.FromDate, request.ToDate));
                html.AppendLine(CreateBlankTable());

                // Booking All India
                var q2 = $@"SELECT SUM(CASE WHEN PRODUCT_CODE='AIR' THEN TOTAL_CHARGE ELSE 0 END ) AS AIR_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS AIR_WT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END ) AS AIR_DKT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN TOTAL_CHARGE ELSE 0 END ) AS TRAIN_AMT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS TRAIN_WT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END ) AS TRAIN_DKT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN TOTAL_CHARGE ELSE 0 END ) AS ROAD_AMT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) AS ROAD_WT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) AS ROAD_DKT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN TOTAL_CHARGE ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN TOTAL_CHARGE ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN TOTAL_CHARGE ELSE 0 END )  TOT_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) TOT_WT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) TOT_DKT
            from dwb_data where CAST(dwb_date AS DATE) between '{request.FromDate}' and '{request.ToDate}'  and payment_type NOT IN ('CANCEL','FOC')  and product_code<>'WHS'  {whereOrigin} order by 1";

                var dt2 = await GetDataTableAsync(conn, q2, cancellationToken);
                html.AppendLine(CreateHTMLBAI(dt2, request.Branch, request.FromDate, request.ToDate));
                html.AppendLine(CreateBlankTable());

                // Delivery Branch Wise
                var q3 = $@"SELECT DELIVERY_BRN, '0' AS AIR_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS AIR_WT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END ) AS AIR_DKT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN total_charge ELSE 0 END ) AS AIR_AMT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS TRAIN_WT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END ) AS TRAIN_DKT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN total_charge ELSE 0 END ) AS TRAIN_AMT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) AS ROAD_WT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) AS ROAD_DKT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN total_charge ELSE 0 END ) AS ROAD_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN TOTAL_CHARGE ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN TOTAL_CHARGE ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN')  THEN TOTAL_CHARGE ELSE 0 END ) TOT_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END )+  
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) TOT_WT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) TOT_DKT
                      from dwb_data where CAST(DELIVERY_TIME AS DATE) between '{request.FromDate}' and '{request.ToDate}' and payment_type NOT IN ('CANCEL','FOC')  and product_code<>'WHS'  {whereDest} group by DELIVERY_BRN order by 1";

                var dt3 = await GetDataTableAsync(conn, q3, cancellationToken);
                html.AppendLine(CreateHTMLDBW(dt3, request.Branch, request.FromDate, request.ToDate));
                html.AppendLine(CreateBlankTable());

                // Delivery All India
                var q4 = $@"SELECT '0' AS AIR_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS AIR_WT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END ) AS AIR_DKT,
             SUM(CASE WHEN PRODUCT_CODE='AIR' THEN total_charge ELSE 0 END ) AS AIR_AMT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END ) AS TRAIN_WT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END ) AS TRAIN_DKT,
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN total_charge ELSE 0 END ) AS TRAIN_AMT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) AS ROAD_WT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) AS ROAD_DKT,
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN total_charge ELSE 0 END ) AS ROAD_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN TOTAL_CHARGE ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN TOTAL_CHARGE ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN')  THEN TOTAL_CHARGE ELSE 0 END ) TOT_AMT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN CHARGABLE_WEIGHT ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN CHARGABLE_WEIGHT ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN CHARGABLE_WEIGHT ELSE 0 END ) TOT_WT,
            SUM(CASE WHEN PRODUCT_CODE='AIR' THEN 1 ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE='TRAIN' THEN 1 ELSE 0 END )+
            SUM(CASE WHEN PRODUCT_CODE NOT IN ('AIR','TRAIN') THEN 1 ELSE 0 END ) TOT_DKT
            from dwb_data where CAST(DELIVERY_TIME AS DATE) between '{request.FromDate}' and '{request.ToDate}' and payment_type NOT IN ('CANCEL','FOC')  and product_code<>'WHS' {whereDest} order by 1";

                var dt4 = await GetDataTableAsync(conn, q4, cancellationToken);
                html.AppendLine(CreateHTMLDAI(dt4, request.Branch, request.FromDate, request.ToDate));
                html.AppendLine(CreateBlankTable());

                // Bill summary
                var q5 = $@"SELECT BRANCH_CODE,SUM(OPENING_BAL) OPENING_BAL,SUM(BILL_RAISED) BILL_RAISED,SUM(BILL_RELIASED) BILL_RELIASED,
                    (SUM(OPENING_BAL)+SUM(BILL_RAISED))-SUM(BILL_RELIASED) AS CLOSING
                     FROM (
                    SELECT FTB.BRANCH_CODE,CEILING(SUM(FTB.DEBIT_AMOUNT)-SUM(FTB.CREDIT_AMOUNT)) AS OPENING_BAL,'0' BILL_RAISED,'0' BILL_RELIASED
                    FROM FIN_TRIAL_BALANCE FTB
                    WHERE CAST(FTB.EOM_DATE AS DATE)>='{request.FromDate}' AND CAST(FTB.EOM_DATE AS DATE)<'{request.FromDate}' AND FTB.ACCOUNT_CODE='10049L' {whereBillBranch}  GROUP BY FTB.BRANCH_CODE 
                    UNION
                    SELECT FTB.BRANCH_CODE,CEILING(SUM(FTB.OPENING_AMOUNT)) AS OPENING_BAL,'0' BILL_RAISED,'0' BILL_RELIASED
                    FROM FIN_TRIAL_BALANCE_OPENING FTB
                    WHERE FTB.FINANCIAL_YEAR='{finYearInt}{finYearInt + 1}' AND FTB.ACCOUNT_CODE='10049L' {whereBillBranch}  GROUP BY FTB.BRANCH_CODE  
                    UNION
                    SELECT FTB.BRANCH_CODE,'0' OPENING_BAL,CEILING(SUM(ISNULL(FTB.DEBIT_AMOUNT,0))) BILL_RAISED,'0' BILL_RELIASED 
                    FROM FIN_GL_TRANS_LINES FTB
                    WHERE CAST(FTB.DOC_DATE AS DATE) BETWEEN '{request.FromDate}' and '{request.ToDate}' {whereBillBranch} 
                    AND FTB.ACCOUNT_CODE='10049L' AND FTB.DOC_TYPE='BILL' AND FTB.DOC_STATUS='APPROVED'
                    GROUP BY FTB.BRANCH_CODE
                    UNION
                    SELECT FTB.BRANCH_CODE,'0' OPENING_BAL,'0' BILL_RAISED,CEILING(SUM(ISNULL(FTB.CREDIT_AMOUNT,0))) BILL_RELIASED 
                    FROM FIN_GL_TRANS_LINES FTB
                    WHERE CAST(FTB.DOC_DATE AS DATE) BETWEEN '{request.FromDate}' and '{request.ToDate}' {whereBillBranch} 
                    AND FTB.ACCOUNT_CODE='10049L' AND FTB.DOC_TYPE='MR' AND FTB.DOC_STATUS='APPROVED'
                    GROUP BY FTB.BRANCH_CODE 
                    ) C
                    GROUP BY C.BRANCH_CODE
                    ORDER BY 1";

                var dt5 = await GetDataTableAsync(conn, q5, cancellationToken);
                html.AppendLine(CreateHTMLBILL(dt5, request.Branch, request.FromDate, request.ToDate));
                html.AppendLine(CreateBlankTable());

                // Income & Expense: build month-wise select expressions
                var selectClause = Enumerable.Repeat("'0'", 12).ToArray();
                var selectClauseExpense = Enumerable.Repeat("'0'", 12).ToArray();
                var frm = DateTime.Parse(request.FromDate);
                var to = DateTime.Parse(request.ToDate);
                while (frm < to)
                {
                    var m = frm.ToString("MMM").ToUpper();
                    switch (m)
                    {
                        case "APR":
                            selectClause[0] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='4-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[0] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='4-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "MAY":
                            selectClause[1] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='5-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[1] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='5-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "JUN":
                            selectClause[2] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='6-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[2] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='6-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "JUL":
                            selectClause[3] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='7-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[3] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='7-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "AUG":
                            selectClause[4] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='8-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[4] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='8-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "SEP":
                            selectClause[5] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='9-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[5] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='9-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "OCT":
                            selectClause[6] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='10-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[6] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='10-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "NOV":
                            selectClause[7] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='11-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[7] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='11-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "DEC":
                            selectClause[8] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='12-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[8] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='12-20{finYearInt}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "JAN":
                            selectClause[9] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='1-20{finYearInt + 1}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[9] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='1-20{finYearInt + 1}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "FEB":
                            selectClause[10] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='2-20{finYearInt + 1}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[10] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='2-20{finYearInt + 1}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                        case "MAR":
                            selectClause[11] = $"ABS(sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='3-20{finYearInt + 1}' then a.debit_amount-a.credit_amount else 0 end))";
                            selectClauseExpense[11] = $"sum(case when concat(month(a.doc_date),'-', year(a.doc_date))='3-20{finYearInt + 1}' then a.debit_amount-a.credit_amount else 0 end )";
                            break;
                    }
                    frm = frm.AddMonths(1);
                }

                var incomeQuery = $@"SELECT * FROM 
                    (
                select c.schedule_desc Schedule_Desc,a.account_code Account_Code,b.gl_account_desc Account_Desc,
                {selectClause[0]} as 'APR',
                {selectClause[1]} as 'MAY',
                {selectClause[2]} as 'JUN',
                {selectClause[3]} as JUL,
                {selectClause[4]} as 'AUG',
                {selectClause[5]} as 'SEP',
                {selectClause[6]} as 'OCT',
                {selectClause[7]} as 'NOV',
                {selectClause[8]} as 'DEC',
                {selectClause[9]} as 'JAN',
                {selectClause[10]} as 'FEB',
                {selectClause[11]} as 'MAR',
                {selectClause[0]}+{selectClause[1]}+{selectClause[2]}+{selectClause[3]}+{selectClause[4]}+{selectClause[5]}+{selectClause[6]}+{selectClause[7]}+{selectClause[8]}+{selectClause[9]}+{selectClause[10]}+{selectClause[11]} as  'GT'
                ,c.seq_no,c.account_nature_desc,c.schedule_code 
                from fin_gl_trans_lines a,fin_gl_accounts b,income_expense_group c where a.financial_year='{finYearInt}{finYearInt + 1}' 
                {whereBranch} AND A.DOC_STATUS='APPROVED'
                and a.account_code in (select account_code from income_expense_group) and a.account_code=b.gl_account_code
                and c.account_code=a.account_code and c.account_code=b.gl_account_code
                AND C.ACCOUNT_NATURE_DESC='INCOME' AND SUBSTRING(CONVERT(VARCHAR,C.SCHEDULE_CODE),1,1)='4'
                group by a.account_code,b.gl_account_desc,c.schedule_desc,c.seq_no,c.account_code,c.account_nature_desc,c.schedule_code
                UNION
                select c.schedule_desc Schedule_Desc,a.account_code Account_Code,b.gl_account_desc Account_Desc,
                {selectClauseExpense[0]} as 'APR',
                {selectClauseExpense[1]} as 'MAY',
                {selectClauseExpense[2]} as 'JUN',
                {selectClauseExpense[3]} as JUL,
                {selectClauseExpense[4]} as 'AUG',
                {selectClauseExpense[5]} as 'SEP',
                {selectClauseExpense[6]} as 'OCT',
                {selectClauseExpense[7]} as 'NOV',
                {selectClauseExpense[8]} as 'DEC',
                {selectClauseExpense[9]} as 'JAN',
                {selectClauseExpense[10]} as 'FEB',
                {selectClauseExpense[11]} as 'MAR',
                {selectClauseExpense[0]}+{selectClauseExpense[1]}+{selectClauseExpense[2]}+{selectClauseExpense[3]}+{selectClauseExpense[4]}+{selectClauseExpense[5]}+{selectClauseExpense[6]}+{selectClauseExpense[7]}+{selectClauseExpense[8]}+{selectClauseExpense[9]}+{selectClauseExpense[10]}+{selectClauseExpense[11]} as  'GT'
                ,c.seq_no,c.account_nature_desc,c.schedule_code 
                from fin_gl_trans_lines a,fin_gl_accounts b,income_expense_group c where a.financial_year='{finYearInt}{finYearInt + 1}' 
                {whereBranch} AND A.DOC_STATUS='APPROVED'
                and a.account_code in (select account_code from income_expense_group) and a.account_code=b.gl_account_code
                and c.account_code=a.account_code and c.account_code=b.gl_account_code
                AND C.ACCOUNT_NATURE_DESC='EXPENSES' AND SUBSTRING(CONVERT(VARCHAR,C.SCHEDULE_CODE),1,1)='6'  AND B.GL_ACCOUNT_DESC NOT LIKE '%PAYROLL%'
                group by a.account_code,b.gl_account_desc,c.schedule_desc,c.seq_no,c.account_code,c.account_nature_desc,c.schedule_code
                UNION
                select c.schedule_desc Schedule_Desc,'60221W' Account_Code,'SALARY PAYROLL (ALL)' Account_Desc,
                {selectClauseExpense[0]} as 'APR',
                {selectClauseExpense[1]} as 'MAY',
                {selectClauseExpense[2]} as 'JUN',
                {selectClauseExpense[3]} as JUL,
                {selectClauseExpense[4]} as 'AUG',
                {selectClauseExpense[5]} as 'SEP',
                {selectClauseExpense[6]} as 'OCT',
                {selectClauseExpense[7]} as 'NOV',
                {selectClauseExpense[8]} as 'DEC',
                {selectClauseExpense[9]} as 'JAN',
                {selectClauseExpense[10]} as 'FEB',
                {selectClauseExpense[11]} as 'MAR',
                {selectClauseExpense[0]}+{selectClauseExpense[1]}+{selectClauseExpense[2]}+{selectClauseExpense[3]}+{selectClauseExpense[4]}+{selectClauseExpense[5]}+{selectClauseExpense[6]}+{selectClauseExpense[7]}+{selectClauseExpense[8]}+{selectClauseExpense[9]}+{selectClauseExpense[10]}+{selectClauseExpense[11]} as  'GT'
                ,c.seq_no,c.account_nature_desc,c.schedule_code 
                from fin_gl_trans_lines a,fin_gl_accounts b,income_expense_group c where a.financial_year='{finYearInt}{finYearInt + 1}' 
                {whereBranch} AND A.DOC_STATUS='APPROVED'
                and a.account_code in (select account_code from income_expense_group) and a.account_code=b.gl_account_code
                and c.account_code=a.account_code and c.account_code=b.gl_account_code
                AND C.ACCOUNT_NATURE_DESC='EXPENSES' AND SUBSTRING(CONVERT(VARCHAR,C.SCHEDULE_CODE),1,1)='6' AND B.GL_ACCOUNT_DESC LIKE '%PAYROLL%'
                group by c.schedule_desc,c.seq_no,c.account_nature_desc,c.schedule_code


                ) DUM
                    ORDER BY SEQ_NO,ACCOUNT_CODE";

                var dtIncome = await GetDataTableAsync(conn, incomeQuery, cancellationToken);
                if (dtIncome.Rows.Count > 0)
                {
                    html.AppendLine(CreateHTMLIncomeExpense(dtIncome, finYearInt));
                }

                return new DailyBusinessReportResponse { Html = html.ToString() };
            }
            finally
            {
                if (!wasOpen) conn.Close();
            }
        }

        private async Task<DataTable> GetDataTableAsync(System.Data.Common.DbConnection conn, string sql, CancellationToken cancellationToken)
        {
            var dt = new DataTable();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                {
                    dt.Load(reader);
                }
            }
            return dt;
        }

        private string CreateBlankTable()
        {
            return "<table><tr><td style='height:50px'></td></tr></table>";
        }

        private string CreateHTMLBBW(DataTable dt, string branch, string fromDate, string toDate)
        {
            if (dt == null || dt.Rows.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            sb.AppendLine("<table width='100%' cellpadding='0' cellspacing='0' border='1' style='border-color: Black;' align='center'>");
            sb.AppendLine($"<tr><td colspan='13' style='background-color: #676666; color: white; font-weight: bold;'>Booking Branch Wise for {branch?.ToUpper()} (From:- {fromDate.ToUpper()} To:- {toDate.ToUpper()})</td></tr>");
            sb.AppendLine("<tr>\n<td>Origin</td><td>Air Amt</td><td>Air Wt</td><td>Air Dkt</td><td>Train Amt</td><td>Train Wt</td><td>Train Dkt</td><td>Road Amt</td><td>Road Wt</td><td>Road Dkt</td><td>Total Amt</td><td>Total Wt</td><td>Total Dkt</td>\n</tr>");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r["ORIGIN"]}</td>");
                sb.AppendLine($"<td>{r["AIR_AMT"]}</td>");
                sb.AppendLine($"<td>{r["AIR_WT"]}</td>");
                sb.AppendLine($"<td>{r["AIR_DKT"]}</td>");
                sb.AppendLine($"<td>{r["TRAIN_AMT"]}</td>");
                sb.AppendLine($"<td>{r["TRAIN_WT"]}</td>");
                sb.AppendLine($"<td>{r["TRAIN_DKT"]}</td>");
                sb.AppendLine($"<td>{r["ROAD_AMT"]}</td>");
                sb.AppendLine($"<td>{r["ROAD_WT"]}</td>");
                sb.AppendLine($"<td>{r["ROAD_DKT"]}</td>");
                sb.AppendLine($"<td>{r["TOT_AMT"]}</td>");
                sb.AppendLine($"<td>{r["TOT_WT"]}</td>");
                sb.AppendLine($"<td>{r["TOT_DKT"]}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        private string CreateHTMLBAI(DataTable dt, string branch, string fromDate, string toDate)
        {
            if (dt == null || dt.Rows.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            sb.AppendLine($"<table width='100%' border='1'><tr><td colspan='12'>Booking {branch?.ToUpper()} (Consolidated) (From:- {fromDate.ToUpper()} To:- {toDate.ToUpper()})</td></tr>");
            sb.AppendLine("<tr><td>Air Amt</td><td>Air Wt</td><td>Air Dkt</td><td>Train Amt</td><td>Train Wt</td><td>Train Dkt</td><td>Road Amt</td><td>Road Wt</td><td>Road Dkt</td><td>Total Amt</td><td>Total Wt</td><td>Total Dkt</td></tr>");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r["AIR_AMT"]}</td><td>{r["AIR_WT"]}</td><td>{r["AIR_DKT"]}</td><td>{r["TRAIN_AMT"]}</td><td>{r["TRAIN_WT"]}</td><td>{r["TRAIN_DKT"]}</td><td>{r["ROAD_AMT"]}</td><td>{r["ROAD_WT"]}</td><td>{r["ROAD_DKT"]}</td><td>{r["TOT_AMT"]}</td><td>{r["TOT_WT"]}</td><td>{r["TOT_DKT"]}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        private string CreateHTMLDBW(DataTable dt, string branch, string fromDate, string toDate)
        {
            if (dt == null || dt.Rows.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            sb.AppendLine($"<table width='100%' border='1'><tr><td colspan='13'>Delivery Branch Wise for {branch?.ToUpper()} (From:- {fromDate.ToUpper()} To:- {toDate.ToUpper()})</td></tr>");
            sb.AppendLine("<tr><td>Destination</td><td>Air Amt</td><td>Air Wt</td><td>Air Dkt</td><td>Train Amt</td><td>Train Wt</td><td>Train Dkt</td><td>Road Amt</td><td>Road Wt</td><td>Road Dkt</td><td>Total Amt</td><td>Total Wt</td><td>Total Dkt</td></tr>");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r["DELIVERY_BRN"]}</td>");
                sb.AppendLine($"<td>{r["AIR_AMT"]}</td><td>{r["AIR_WT"]}</td><td>{r["AIR_DKT"]}</td><td>{r["TRAIN_AMT"]}</td><td>{r["TRAIN_WT"]}</td><td>{r["TRAIN_DKT"]}</td><td>{r["ROAD_AMT"]}</td><td>{r["ROAD_WT"]}</td><td>{r["ROAD_DKT"]}</td><td>{r["TOT_AMT"]}</td><td>{r["TOT_WT"]}</td><td>{r["TOT_DKT"]}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        private string CreateHTMLDAI(DataTable dt, string branch, string fromDate, string toDate)
        {
            if (dt == null || dt.Rows.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            sb.AppendLine($"<table width='100%' border='1'><tr><td colspan='12'>Delivery {branch?.ToUpper()} (Consolidated) (From:- {fromDate.ToUpper()} To:- {toDate.ToUpper()})</td></tr>");
            sb.AppendLine("<tr><td>Air Amt</td><td>Air Wt</td><td>Air Dkt</td><td>Train Amt</td><td>Train Wt</td><td>Train Dkt</td><td>Road Amt</td><td>Road Wt</td><td>Road Dkt</td><td>Total Amt</td><td>Total Wt</td><td>Total Dkt</td></tr>");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r["AIR_AMT"]}</td><td>{r["AIR_WT"]}</td><td>{r["AIR_DKT"]}</td><td>{r["TRAIN_AMT"]}</td><td>{r["TRAIN_WT"]}</td><td>{r["TRAIN_DKT"]}</td><td>{r["ROAD_AMT"]}</td><td>{r["ROAD_WT"]}</td><td>{r["ROAD_DKT"]}</td><td>{r["TOT_AMT"]}</td><td>{r["TOT_WT"]}</td><td>{r["TOT_DKT"]}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        private string CreateHTMLBILL(DataTable dt, string branch, string fromDate, string toDate)
        {
            if (dt == null || dt.Rows.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            sb.AppendLine($"<table width='100%' border='1'><tr><td colspan='5'>BILLING</td></tr>");
            sb.AppendLine($"<tr><td colspan='5'>Bill Summary Branch Wise for {branch} (From:- {fromDate.ToUpper()} To:- {toDate.ToUpper()})</td></tr>");
            sb.AppendLine("<tr><td>Branch</td><td>Opening Bal</td><td>Bills Raised</td><td>Bills Realised</td><td>Closing Bal</td></tr>");
            decimal[] totbill = new decimal[4] { 0, 0, 0, 0 };
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r["BRANCH_CODE"]}</td><td>{r["OPENING_BAL"]}</td><td>{r["BILL_RAISED"]}</td><td>{r["BILL_RELIASED"]}</td><td>{r["CLOSING"]}</td>");
                sb.AppendLine("</tr>");
                totbill[0] += Convert.ToDecimal(r["OPENING_BAL"]);
                totbill[1] += Convert.ToDecimal(r["BILL_RAISED"]);
                totbill[2] += Convert.ToDecimal(r["BILL_RELIASED"]);
                totbill[3] += Convert.ToDecimal(r["CLOSING"]);
            }
            sb.AppendLine($"<tr><td>Total</td><td>{totbill[0]}</td><td>{totbill[1]}</td><td>{totbill[2]}</td><td>{totbill[3]}</td></tr>");
            sb.AppendLine("</table>");
            return sb.ToString();
        }

        private string CreateHTMLIncomeExpense(DataTable dt, int finYear)
        {
            if (dt == null || dt.Rows.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            sb.AppendLine("<table width='100%' border='1'>");
            string prev = finYear.ToString();
            string nxt = (finYear + 1).ToString();
            sb.AppendLine($"<tr><td colspan='16'>Income & Expense Report  for  (From:-  To:- ) ({prev}/{nxt})</td></tr>");
            sb.AppendLine("<tr><td>Schedule Desc</td><td>Account Code</td><td>Account Desc</td><td>Apr</td><td>May</td><td>Jun</td><td>Jul</td><td>Aug</td><td>Sep</td><td>Oct</td><td>Nov</td><td>Dec</td><td>Jan</td><td>Feb</td><td>Mar</td><td>Total</td></tr>");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine("<tr>");
                sb.AppendLine($"<td>{r["Schedule_Desc"]}</td><td>{r["Account_Code"]}</td><td>{r["Account_Desc"]}</td><td>{r["APR"]}</td><td>{r["MAY"]}</td><td>{r["JUN"]}</td><td>{r["JUL"]}</td><td>{r["AUG"]}</td><td>{r["SEP"]}</td><td>{r["OCT"]}</td><td>{r["NOV"]}</td><td>{r["DEC"]}</td><td>{r["JAN"]}</td><td>{r["FEB"]}</td><td>{r["MAR"]}</td><td>{r["GT"]}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</table>");
            return sb.ToString();
        }
    }

    public class GetReportBranchesHandler : IRequestHandler<GetReportBranchesQuery, List<BranchOption>>
    {
        private readonly ERPContext _context;

        public GetReportBranchesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<BranchOption>> Handle(GetReportBranchesQuery request, CancellationToken cancellationToken)
        {
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync(cancellationToken);

            try
            {
                var list = new List<BranchOption>();
                var sql = "SELECT BRANCH_CODE, BRANCH_NAME FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY BRANCH_NAME";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            list.Add(new BranchOption
                            {
                                Value = reader["BRANCH_CODE"]?.ToString(),
                                Label = reader["BRANCH_NAME"]?.ToString()
                            });
                        }
                    }
                }
                list.Insert(0, new BranchOption { Value = "ALL", Label = "ALL" });
                return list;
            }
            finally
            {
                if (!wasOpen) conn.Close();
            }
        }
    }

    public class GetReportFinYearsHandler : IRequestHandler<GetReportFinYearsQuery, List<FinYearOption>>
    {
        private readonly ERPContext _context;

        public GetReportFinYearsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<FinYearOption>> Handle(GetReportFinYearsQuery request, CancellationToken cancellationToken)
        {
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync(cancellationToken);

            try
            {
                var list = new List<FinYearOption>();
                var sql = "SELECT DISTINCT FINANCIAL_YEAR FROM FIN_GL_PERIODS ORDER BY FINANCIAL_YEAR DESC";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var fy = reader["FINANCIAL_YEAR"]?.ToString();
                            if (!string.IsNullOrEmpty(fy))
                            {
                                list.Add(new FinYearOption { Value = fy, Label = fy });
                            }
                        }
                    }
                }
                return list;
            }
            finally
            {
                if (!wasOpen) conn.Close();
            }
        }
    }

    public class GetReportZonesHandler : IRequestHandler<GetReportZonesQuery, List<ZoneOption>>
    {
        private readonly ERPContext _context;

        public GetReportZonesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<ZoneOption>> Handle(GetReportZonesQuery request, CancellationToken cancellationToken)
        {
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;
            if (!wasOpen) await conn.OpenAsync(cancellationToken);

            try
            {
                var list = new List<ZoneOption>();
                var sql = "SELECT DISTINCT ZONE FROM BRANCH_MASTER WHERE ISACTIVE='Y' AND ZONE IS NOT NULL ORDER BY ZONE";
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var z = reader["ZONE"]?.ToString();
                            if (!string.IsNullOrEmpty(z))
                            {
                                list.Add(new ZoneOption { Value = z, Label = z });
                            }
                        }
                    }
                }
                list.Insert(0, new ZoneOption { Value = "ALL", Label = "ALL" });
                return list;
            }
            finally
            {
                if (!wasOpen) conn.Close();
            }
        }
    }
}
