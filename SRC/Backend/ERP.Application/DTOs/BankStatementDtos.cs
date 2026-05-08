using System;
using System.Collections.Generic;

namespace ERP.Application.DTOs;

public class BankAccountCodeDto
{
    public string AccountCode { get; set; } = string.Empty;

    public string AccountName { get; set; } = string.Empty;

    public string? BranchCode { get; set; }
}

public class BankAccountNumberDto
{
    public string AccountNo { get; set; } = string.Empty;
}

public class BankStatementRowDto
{
    public string Branch { get; set; } = string.Empty;

    public DateTime? DocDate { get; set; }

    public string DocType { get; set; } = string.Empty;

    public string DocNo { get; set; } = string.Empty;

    public string ChequeNo { get; set; } = string.Empty;

    public DateTime? ChequeDate { get; set; }

    public string AccountDesc { get; set; } = string.Empty;

    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public string Narration { get; set; } = string.Empty;
}

public class BankStatementResultDto
{
    public decimal OpeningBalance { get; set; }

    public decimal ClosingBalance { get; set; }

    public IReadOnlyList<BankStatementRowDto> Rows { get; set; } = Array.Empty<BankStatementRowDto>();
}

