using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers;

public class GetBankAccountNumbersQueryHandler : IRequestHandler<GetBankAccountNumbersQuery, IReadOnlyList<BankAccountNumberDto>>
{
    private readonly ERPContext _context;

    public GetBankAccountNumbersQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BankAccountNumberDto>> Handle(GetBankAccountNumbersQuery request, CancellationToken cancellationToken)
    {
        var codeParam = new SqlParameter("@AccountCode", request.AccountCode.Trim());

        const string sql = @"
SELECT DISTINCT
    AccountNo = BANK_ACCOUNT_NO
FROM FIN_BANK_ACCOUNT
WHERE BANK_ACCOUNT_CODE = @AccountCode
ORDER BY BANK_ACCOUNT_NO";

        return await _context.Database
            .SqlQueryRaw<BankAccountNumberDto>(sql, codeParam)
            .ToListAsync(cancellationToken);
    }
}










