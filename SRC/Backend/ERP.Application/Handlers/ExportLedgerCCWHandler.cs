using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;
using ClosedXML.Excel;

namespace ERP.Application.Handlers
{
    public class ExportLedgerCCWHandler
        : IRequestHandler<ExportLedgerCCWCommand, byte[]>
    {
        private readonly ERPContext _context;

        public ExportLedgerCCWHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<byte[]> Handle(
            ExportLedgerCCWCommand command,
            CancellationToken cancellationToken)
        {
            var r = command.Request;

            var fromDate = DateTime.ParseExact(
                "01-" + r.FromMonth,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture
            );

            var toDate = DateTime.ParseExact(
                "01-" + r.ToMonth,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture
            ).AddMonths(1).AddDays(-1);

            var where1 = $" AND BRANCH_CODE = '{r.Branch}' ";
            var where2 = $" AND BRANCH_CODE = '{r.Branch}' ";

            if (!string.IsNullOrWhiteSpace(r.CostCode))
            {
                var cost = r.CostCode.Split('>')[1].Trim();
                where1 += $" AND COST_CODE = '{cost}' ";
                where2 += $" AND COST_CODE = '{cost}' ";
            }

            var sql = $@"
                SELECT 
                    BRANCH_CODE,
                    CONCAT(
                        LEDGER_COST_CODE,
                        ' (',
                        (
                            SELECT TOP 1 cost_code_desc 
                            FROM fin_cost_code_mast 
                            WHERE CONCAT(cost_code_id,'-',branch_code,'-',cost_code) = LEDGER_COST_CODE
                        ),
                        ')'
                    ) AS LEDGER_COST_CODE,
                    SUM(ISNULL(OPENING_Balance,0)) AS OPENING_Balance
                FROM
                (
                    SELECT 
                        BRANCH_CODE,
                        ISNULL(LEDGER_COST_CODE,'NNNN') AS LEDGER_COST_CODE,
                        SUM(OPENING_AMOUNT) AS OPENING_Balance
                    FROM FIN_TRIAL_BALANCE_OPENING FTBO
                    JOIN fin_gl_periods FGP 
                        ON FTBO.FINANCIAL_YEAR = FGP.FINANCIAL_YEAR
                    WHERE 
                        '{fromDate:dd-MMM-yyyy}' BETWEEN YEAR_START_DATE AND YEAR_END_DATE
                        {where1}
                    GROUP BY 
                        BRANCH_CODE,
                        ISNULL(LEDGER_COST_CODE,'NNNN')

                    UNION

                    SELECT 
                        BRANCH_CODE,
                        ISNULL(LEDGER_COST_CODE,'NNNN') AS LEDGER_COST_CODE,
                        SUM(c.debit_amount) - SUM(c.credit_amount) AS OPENING_Balance
                    FROM FIN_TRIAL_BALANCE c
                    WHERE 
                        c.EOM_DATE >= (
                            SELECT TOP 1 YEAR_START_DATE 
                            FROM fin_gl_periods 
                            WHERE '{fromDate:dd-MMM-yyyy}' BETWEEN YEAR_START_DATE AND YEAR_END_DATE
                        )
                        AND EOM_DATE < '{fromDate:dd-MMM-yyyy}'
                        {where1}
                    GROUP BY 
                        BRANCH_CODE,
                        ISNULL(LEDGER_COST_CODE,'NNNN')

                    UNION

                    SELECT DISTINCT 
                        BRANCH_CODE,
                        CASE 
                            WHEN ISNULL(COST_CODE,'') = '' 
                                THEN 'NNNN'
                            ELSE CONCAT(cost_code_type,'-',cost_code_branch,'-',cost_code)
                        END AS LEDGER_COST_CODE,
                        0 AS OPENING_Balance
                    FROM FIN_GL_TRANS_LINES
                    WHERE 
                        CONVERT(date, DOC_DATE) 
                            BETWEEN '{fromDate:dd-MMM-yyyy}' AND '{toDate:dd-MMM-yyyy}'
                        {where1}
                ) A
                GROUP BY 
                    BRANCH_CODE,
                    LEDGER_COST_CODE
                ORDER BY 
                    BRANCH_CODE,
                    LEDGER_COST_CODE;
                ";

            var dt = new DataTable();

            using var conn = _context.Database.GetDbConnection();
            using var cmd = conn.CreateCommand();

            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;

            if (conn.State != ConnectionState.Open)
                await conn.OpenAsync(cancellationToken);

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            dt.Load(reader);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Ledger");
            ws.Cell(1, 1).InsertTable(dt, "LedgerCCW", true);

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);

            return ms.ToArray();
        }
    }
}
