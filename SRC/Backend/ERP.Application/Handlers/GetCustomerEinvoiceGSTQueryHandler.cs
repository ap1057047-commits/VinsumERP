using ERP.Application.Queries;
using ERP.Domain.Entities.Current;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomerEinvoiceGSTQueryHandler : IRequestHandler<GetCustomerEinvoiceGSTQuery, List<CustomerEinvoice>>
    {
        private readonly ERPContext _context;

        public GetCustomerEinvoiceGSTQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerEinvoice>> Handle(GetCustomerEinvoiceGSTQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.SearchQuery))
                return new List<CustomerEinvoice>();

            var customers = await _context.Database
                .SqlQueryRaw<CustomerEinvoice>(@"SELECT [CUSTOMER_CODE] AS CustomerCode
                      ,[CORP_CUST_CODE] AS CorpCustCode
                      ,[LEGAL_NAME] AS LegalName
                      ,[TRADE_NAME] AS TradeName
                      ,[ADDRESS],[GSTIN]
                      ,[BRANCH_NAME] AS BranchName
                      ,[ST],[LOCATION],[BNO]
                      ,[STATE_CODE] AS StateCode
                      ,[DISTRIC],[CITY],[FLNO],[LT],[PINCODE],[LG]
                      ,[CREATE_DATE] AS CreateDate
                      ,[DTY] FROM CUSTOMER_EINVOICE where gstin='" + request.SearchQuery + "';")
               .ToListAsync(cancellationToken);

            return customers;
        }
    }
}
