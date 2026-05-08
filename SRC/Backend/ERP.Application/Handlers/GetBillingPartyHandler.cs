using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetBillingPartyHandler : IRequestHandler<GetBillingPartyQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _context;

        public GetBillingPartyHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DropdownItemDto>> Handle(GetBillingPartyQuery request, CancellationToken cancellationToken)
        {
            string strQuery = string.Empty;
            string customerCodeParam = string.Empty;

            switch (request.PaymentBy)
            {
                case "CONSIGNOR":
                    strQuery = "CONSIGNOR_QUERY";
                    if (string.IsNullOrEmpty(request?.Consignor))
                        return [];
                    customerCodeParam = request.Consignor;
                    break;
                case "CONSIGNEE":
                    strQuery = "CONSIGNEE_QUERY";
                    if (string.IsNullOrEmpty(request?.Consignee))
                        return [];
                    customerCodeParam = request.Consignee;
                    break;
                case "OTHER PARTY":
                    strQuery = "OTHER_PARTY_QUERY";
                    if (string.IsNullOrEmpty(request?.CustomerLocation))
                        return [];
                    customerCodeParam = request.CustomerLocation;
                    break;
                default:
                    // Return empty list for unhandled cases
                    return new List<DropdownItemDto>();
            }

            string baseSql = @"
            SELECT 
                CONCAT(
                    ISNULL(c.CUSTOMER_CODE, 0), '>', ISNULL(c.ADDRESS, ''), ',', ISNULL(c.CITY, ''), ',', 
                    ISNULL(c.STATE, ''), ',', ISNULL(c.PIN_code, 0), '>', ISNULL(c.Landline_no1, 0), '>', 
                    ISNULL(c.MOBILE_NO1, 0), '>', ISNULL(c.E_MAIL1, '') ,'>', ISNULL(c.CFT, 10),'>',
                    ISNULL(c.PAN_NUMBER, ''),'>', ISNULL(c.GSTIN, ''),'>',c.CUSTOMER_NAME
                ) AS Value,
                CONCAT(c.CUSTOMER_NAME, ' : ', ISNULL(c.CUSTOMER_CODE, 0)) AS Text
            FROM CUSTOMER c
            WHERE c.IsActive='Y' AND LEN(ISNULL(C.GSTIN,'')) >= 15 
            ";

            string finalSql;
            List<SqlParameter> parameters = new List<SqlParameter>();

            switch (strQuery)
            {
                case "CONSIGNOR_QUERY":
                case "CONSIGNEE_QUERY":
                    finalSql = baseSql + " AND c.CUSTOMER_CODE=@CustomerCodeParam ORDER BY 2";
                    parameters.Add(new SqlParameter("@CustomerCodeParam", customerCodeParam));
                    break;
                case "OTHER_PARTY_QUERY":
                    finalSql = baseSql + " AND c.BRANCH=@BranchCodeParam ORDER BY 2";
                    parameters.Add(new SqlParameter("@BranchCodeParam", request.CustomerLocation));
                    break;
                default:
                    return new List<DropdownItemDto>();
            }

            var results = await _context.Database
            .SqlQueryRaw<DropdownItemDto>(finalSql, parameters.ToArray())
            .ToListAsync(cancellationToken);

            return results;
        }
    }
}
