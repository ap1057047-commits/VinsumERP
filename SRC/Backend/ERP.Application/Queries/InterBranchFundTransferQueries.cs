using ERP.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Queries
{
    public record GetFinancialYearQuery() : IRequest<List<FinancialYearDetails>>;

    public record GetDocumentTypesQuery() : IRequest<List<DocumentTypeDetails>>;

    public record GetBankListQuery(string payMode) : IRequest<List<BankAccountDetails>>;

}
