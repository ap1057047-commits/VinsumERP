using System;
using System.Collections.Generic;
using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Queries;

public record GetBankAccountCodesQuery(string? SearchTerm) : IRequest<IReadOnlyList<BankAccountCodeDto>>;

public record GetBankAccountNumbersQuery(string AccountCode) : IRequest<IReadOnlyList<BankAccountNumberDto>>;

public record GetBankStatementQuery(string AccountCode, string AccountNo, DateTime FromDate, DateTime ToDate) : IRequest<BankStatementResultDto>;










