using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    internal class DocketBillingDetailsHandler : IRequestHandler<DocketBillingQueries, List<DocketBillingResponse>>
, IRequestHandler<UpdateDocketBillingDataCommand, CommonResponse>
    {
        private readonly ERPContext _dbContext;

        public DocketBillingDetailsHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DocketBillingResponse>> Handle(DocketBillingQueries request, CancellationToken cancellationToken)
        {


            string sql = @"
            SELECT 
                DWB.DWBNO AS [DocketNo],
                FORMAT(DWB.DWB_DATE, 'dd-MMM-yyyy') AS [Docket_Date],
                DWB.ORIGIN,
                DWB.DESTINATION,
                DWB.BillBrn AS [Bill_Branch],
                CM.CUSTOMER_NAME + ' > ' + CAST(CM.CUSTOMER_CODE AS VARCHAR) AS [Bill_Customer_Code]
            FROM DWB_DATA DWB
            JOIN Customer CM ON DWB.BILL_CUSTOMER_CODE = CM.CUSTOMER_CODE
            WHERE DWB.DWBNO IN (Select Item From SplitString(@DocketNumbers, ',') ss)";

            // Dapper handles the array/list mapping to SQL IN clause automatically

            return await _dbContext.Database
                .SqlQueryRaw<DocketBillingResponse>(sql, new SqlParameter("@DocketNumbers",string.Join("," ,request.DocketNumbers)))
                .ToListAsync(cancellationToken);
        }


        public async Task<CommonResponse> Handle(UpdateDocketBillingDataCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse(); 
            try
            {
                using (var conn = _dbContext.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "usp_UpdateDocketBillingData";

                    cmd.Parameters.Add(new SqlParameter("@BillBranch", request.BillBranch));
                    cmd.Parameters.Add(new SqlParameter("@BillCustomerCode", request.BillCustomerCode));
                    cmd.Parameters.Add(new SqlParameter("@UserCode", request.UserCode));
                    cmd.Parameters.Add(new SqlParameter("@DocketNumbers", string.Join(",", request.DocketNumbers))); 

                    await conn.OpenAsync(cancellationToken);
                    var result = await cmd.ExecuteNonQueryAsync(cancellationToken);
                    response.IsSuccess = Convert.ToBoolean(result);
                    response.Message = "Data Updated Successfully";
                }

            }
            catch (Exception ex)
            {
                {
                    response.IsSuccess = false;
                    response.Message = ex.Message;

                }               
            }
            return response;

        }
    }
}
