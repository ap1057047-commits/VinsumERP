using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBankStatementQueryHandler : IRequestHandler<GetBankStatementQuery, BankStatementResultDto>
{
    private readonly ERPContext _context;

    private const string OpeningBalanceSql = @"
SELECT
    Balance = ISNULL(SUM(ISNULL(CREDIT_AMOUNT, 0) - ISNULL(DEBIT_AMOUNT, 0)), 0)
FROM FIN_BANK_STATEMENT
WHERE BANK_ACCOUNT_CODE = @AccountCode
  AND BANK_ACCOUNT_NO = @AccountNo
  AND TRANSACTION_DATE < @FromDate";

    private const string PeriodNetSql = @"
SELECT
    Balance = ISNULL(SUM(ISNULL(CREDIT_AMOUNT, 0) - ISNULL(DEBIT_AMOUNT, 0)), 0)
FROM FIN_BANK_STATEMENT
WHERE BANK_ACCOUNT_CODE = @AccountCode
  AND BANK_ACCOUNT_NO = @AccountNo
  AND TRANSACTION_DATE BETWEEN @FromDate AND @ToDate";

    private const string TransactionsSql = @"
SELECT
    Branch = FBS.BRANCH_CODE,
    DocDate = CAST(FBS.TRANSACTION_DATE AS DATETIME),
    DocType = CASE
                  WHEN ISNULL(FBS.DEBIT_AMOUNT, 0) > 0 THEN 'DR'
                  WHEN ISNULL(FBS.CREDIT_AMOUNT, 0) > 0 THEN 'CR'
                  ELSE ISNULL(FBS.DR_CR, '')
              END,
    DocNo = ISNULL(FBS.TRANSACTION_ID, ''),
    ChequeNo = ISNULL(FBS.chq_ref_no, ''),
    ChequeDate = CAST(FBS.CHEQUE_REF_DATE AS DATETIME),
    AccountDesc = ISNULL(FBA.BANK_NAME, FBS.BANK_ACCOUNT_CODE),
    DebitAmount = FBS.DEBIT_AMOUNT,
    CreditAmount = FBS.CREDIT_AMOUNT,
    Narration = ISNULL(FBS.NARRATION, '')
FROM FIN_BANK_STATEMENT FBS
LEFT JOIN FIN_BANK_ACCOUNT FBA ON FBA.BANK_ACCOUNT_CODE = FBS.BANK_ACCOUNT_CODE AND FBA.BANK_ACCOUNT_NO = FBS.BANK_ACCOUNT_NO
WHERE FBS.BANK_ACCOUNT_CODE = @AccountCode
  AND FBS.BANK_ACCOUNT_NO = @AccountNo
  AND FBS.TRANSACTION_DATE BETWEEN @FromDate AND @ToDate
ORDER BY FBS.TRANSACTION_DATE, FBS.TRANSACTION_ID";

    public GetBankStatementQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<BankStatementResultDto> Handle(GetBankStatementQuery request, CancellationToken cancellationToken)
    {
        var codeParam = new SqlParameter("@AccountCode", request.AccountCode.Trim());
        var accountNoParam = new SqlParameter("@AccountNo", request.AccountNo.Trim());
        var fromParam = new SqlParameter("@FromDate", request.FromDate.Date);
        var toParam = new SqlParameter("@ToDate", request.ToDate.Date);

        var openingBalance = await FetchSingleDecimalAsync(OpeningBalanceSql, cancellationToken, codeParam, accountNoParam, fromParam);
        var periodNet = await FetchSingleDecimalAsync(PeriodNetSql, cancellationToken, codeParam, accountNoParam, fromParam, toParam);

        var rows = await _context.Database
            .SqlQueryRaw<BankStatementRowDto>(TransactionsSql, codeParam, accountNoParam, fromParam, toParam)
            .ToListAsync(cancellationToken);

        var closingBalance = openingBalance + periodNet;

        return new BankStatementResultDto
        {
            OpeningBalance = openingBalance,
            ClosingBalance = closingBalance,
            Rows = rows
        };
    }

    private async Task<decimal> FetchSingleDecimalAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
    {
        var result = await _context.Database
            .SqlQueryRaw<ScalarDecimalResult>(sql, parameters)
            .FirstOrDefaultAsync(cancellationToken);

        return result?.Balance ?? 0m;
    }

    private sealed class ScalarDecimalResult
    {
        public decimal? Balance { get; set; }
    }
}










