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

public class GetBankAccountCodesQueryHandler : IRequestHandler<GetBankAccountCodesQuery, IReadOnlyList<BankAccountCodeDto>>
{
    private readonly ERPContext _context;

    public GetBankAccountCodesQueryHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BankAccountCodeDto>> Handle(GetBankAccountCodesQuery request, CancellationToken cancellationToken)
    {
        var searchParam = new SqlParameter("@Search", request.SearchTerm?.Trim() ?? string.Empty);

        const string sql = @"
SELECT DISTINCT TOP (100)
    AccountCode = BANK_ACCOUNT_CODE,
    AccountName = BANK_NAME,
    BranchCode = BRANCH_CODE
FROM FIN_BANK_ACCOUNT
WHERE (@Search = ''
       OR BANK_ACCOUNT_CODE LIKE '%' + @Search + '%'
       OR BANK_NAME LIKE '%' + @Search + '%')
ORDER BY BANK_ACCOUNT_CODE";

        return await _context.Database
            .SqlQueryRaw<BankAccountCodeDto>(sql, searchParam)
            .ToListAsync(cancellationToken);
    }
}










