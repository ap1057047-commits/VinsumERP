using ERP.Application.Queries;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetFlowIdHandler : IRequestHandler<GetFlowIdQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _dbContext;

        public GetFlowIdHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DropdownItemDto>> Handle(GetFlowIdQuery request, CancellationToken cancellationToken)
        {
            string serviceType = request.ServiceTypePackaging?.Trim().ToUpper();
            string fromCustomerCode = request.Consignor;
            string toCustomerCode = request.Consignee;
            string returnCustomerCode = request.ReturnCustomer?.Trim();
            string currentBranch = request.CurrentBranch?.Trim();
            string deliveryBranch = request.DeliveryBranch?.Trim();

            string finalSql = string.Empty;
            List<SqlParameter> parameters = new List<SqlParameter>();

            const string baseSelect = @"
            SELECT 
                CAST(RPE_KIT_ID AS VARCHAR)+' > '+SUBSTRING(FLOW_ID, (P4.POS)+1,100 ) AS Text,
                CAST(FLOW_SYSTEM_ID AS VARCHAR)+'>'+CAST(FLOW_SYSTEM_PART_ID AS VARCHAR)+'>'+FLOW_ID AS Value
            FROM RPE_FLOW_MASTER
            CROSS APPLY (SELECT (CHARINDEX('/', FLOW_ID))) AS P1(POS)
            CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P1.POS + 1))) AS P2(POS)
            CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P2.POS + 1))) AS P3(POS)
            CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P3.POS + 1))) AS P4(POS)
            WHERE DIVISION='VINSUM'
            ";

            // 2. Determine the query based on the service type
            switch (serviceType)
            {
                case "ISSUE":
                    finalSql = baseSelect + " AND FROM_CUSTOMER=@FromCustomer AND FROM_BRANCH=@CurrentBranch";
                    parameters.Add(new SqlParameter("@FromCustomer", fromCustomerCode));
                    parameters.Add(new SqlParameter("@CurrentBranch", currentBranch));
                    break;

                case "TRANSFER":
                    finalSql = baseSelect + " AND TO_CUSTOMER=@ToCustomer AND FROM_CUSTOMER=@FromCustomer AND FROM_BRANCH=@CurrentBranch AND TO_BRANCH=@ToBranch";
                    parameters.Add(new SqlParameter("@ToCustomer", toCustomerCode));
                    parameters.Add(new SqlParameter("@FromCustomer", fromCustomerCode));
                    parameters.Add(new SqlParameter("@CurrentBranch", currentBranch));
                    parameters.Add(new SqlParameter("@ToBranch", deliveryBranch));
                    break;

                case "COLLECTION":
                    finalSql = baseSelect + " AND FROM_CUSTOMER=@ReturnCustomer AND TO_CUSTOMER=@ToCustomer AND TO_BRANCH=@CurrentBranch";
                    parameters.Add(new SqlParameter("@ReturnCustomer", returnCustomerCode));
                    parameters.Add(new SqlParameter("@ToCustomer", fromCustomerCode));
                    parameters.Add(new SqlParameter("@CurrentBranch", currentBranch));
                    break;

                case "RETURN":
                    finalSql = baseSelect + " AND FROM_CUSTOMER=@ReturnCustomer AND TO_BRANCH=@CurrentBranch";
                    parameters.Add(new SqlParameter("@ReturnCustomer", returnCustomerCode));
                    parameters.Add(new SqlParameter("@CurrentBranch", currentBranch));
                    break;

                case "STOCK TRANSFER":
                    finalSql = baseSelect + " AND FROM_CUSTOMER=@ReturnCustomer";
                    parameters.Add(new SqlParameter("@ReturnCustomer", returnCustomerCode));
                    break;

                default:
                    return new List<DropdownItemDto>();
            }

            var results = await _dbContext.Database
                .SqlQueryRaw<DropdownItemDto>(finalSql, parameters.ToArray())
                .ToListAsync(cancellationToken);

            return results;
        }
    }
}
