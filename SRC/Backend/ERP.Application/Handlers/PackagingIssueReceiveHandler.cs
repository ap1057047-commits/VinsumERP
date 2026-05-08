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
    public class PackagingIssueReceiveHandler :
        IRequestHandler<GetPackagingIssueCustomersQuery, List<CustomerOptionDto>>,
        IRequestHandler<GetPackagingIssueInvoicesQuery, List<Dictionary<string, object>>>,
        IRequestHandler<GetPackagingProductDetailsQuery, List<Dictionary<string, object>>>,
        IRequestHandler<SubmitPackagingIssueReceiveCommand, PackagingIssueReceiveSubmitResponse>
    {
        private readonly ERPContext _context;

        public PackagingIssueReceiveHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerOptionDto>> Handle(GetPackagingIssueCustomersQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT distinct login_id val, cust_name text FROM AxpVinsum.dbo.cust_portal_login 
                        WHERE ISNULL(valid,'N')='Y' and isnull(cust_name,'')<>'' ORDER BY 2";

            var dt = await GetDataTableAsync(sql, cancellationToken);
            var result = new List<CustomerOptionDto>();
            foreach (DataRow row in dt.Rows)
            {
                result.Add(new CustomerOptionDto
                {
                    VAL = row["val"]?.ToString(),
                    TEXT = row["text"]?.ToString()
                });
            }
            return result;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetPackagingIssueInvoicesQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT DISTINCT TOP 50 DWB.DWBNO,FORMAT(DWB.DWB_DATE,'dd-MMM-yyyy') DWB_DATE,DWB.TOTAL_PCS QTY,
                        CONCAT(CNEE.CUSTOMER_CODE,' - ',CNEE.CUSTOMER_NAME) CNEE_DETAIL,CNEE_BRN.BRANCH_NAME
                        ,STUFF ((SELECT DISTINCT ' |  ' + CASE WHEN ISNULL(B.MASTER_KIT_ID,'')='' THEN CAST(B.PRODUCT_TYPE AS VARCHAR)+' ('+CAST(D.RPE_SYSTEM_ID AS VARCHAR)+') ('+CAST(B.QUANTITY AS VARCHAR)+')' ELSE
                        CAST(C.KIT_TYPE AS VARCHAR) + '(' + CAST(B.MASTER_KIT_ID AS VARCHAR)+ ')(' + CAST(B.KIT_QTY AS VARCHAR)+ ')' END
                        FROM   DWBPRODUCTDETAIL B
                        LEFT JOIN AXPVINSUM.DBO.RPE_KIT_MASTER C ON (C.KIT_SYSTEM_ID= B.MASTER_KIT_ID )
                        LEFT JOIN AXPVINSUM.DBO.RPE_ID_MASTER D ON (D.RPE_ID= B.KIT_ID )
                        WHERE  DWB.DWBNO=B.DWBNO FOR XML PATH('')), 1,1, '') [Product_Detail]
                        FROM DWB_DATA DWB WITH(NOLOCK)
                        JOIN CUSTOMER CNEE WITH(NOLOCK) ON (DWB.CONSIGNEE_CODE=CNEE.CUSTOMER_CODE)
                        JOIN BRANCH_MASTER CNEE_BRN WITH(NOLOCK) ON (CNEE.BRANCH=CNEE_BRN.BRANCH_CODE)
                        JOIN CUST_PORTAL_LOGIN CPL WITH(NOLOCK) ON (CNEE.CORP_CUST_CODE=CPL.CORP_CUST_CODE)
                        JOIN DWBPRODUCTDETAIL PD WITH(NOLOCK) ON (DWB.DWBNO=PD.DWBNO AND ISNULL(PD.MASTER_KIT_ID,'')<>'')
                        LEFT JOIN ISSUE_TRANSFER_IN ITN WITH(NOLOCK) ON (ITN.DWBNO=DWB.DWBNO)
                        WHERE P_SERVICE='Packaging' AND P_SERVICE_TYPE='ISSUE' AND DELIVERY_TIME IS NULL
                        AND CPL.LOGIN_ID=@customerId";

            var dt = await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@customerId", request.CustomerId));

            var result = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                result.Add(dict);
            }
            return result;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetPackagingProductDetailsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT PD.PRODUCT_TYPE [Product_Type],PD.KIT_ID [Product_Desc],pd.QUANTITY [Quantity]
                        ,CAST(C.OUTER_LENGTH AS VARCHAR)+' * '+CAST(C.OUTER_BREADTH AS VARCHAR)+' * '+CAST(C.OUTER_HEIGHT AS VARCHAR) [LBH]
                        FROM DWBPRODUCTDETAIL PD WITH(NOLOCK) 
                        JOIN AXPVINSUM.DBO.RPE_ID_MASTER C ON (PD.KIT_ID=C.RPE_ID)
                        WHERE DWBNO=@dwbno";

            var dt = await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@dwbno", request.Dwbno));

            var result = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                result.Add(dict);
            }
            return result;
        }

        public async Task<PackagingIssueReceiveSubmitResponse> Handle(SubmitPackagingIssueReceiveCommand request, CancellationToken cancellationToken)
        {
            var conn = (SqlConnection)_context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                if (!wasOpen) await conn.OpenAsync(cancellationToken);

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        var insertQuery = @"INSERT INTO ISSUE_TRANSFER_IN (DWBNO,RECEIVED_BY,RECEIVED_ON)
                                          VALUES (@dwbno,@receivedBy,GETDATE())";
                        using (var cmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@dwbno", request.Dwbno);
                            cmd.Parameters.AddWithValue("@receivedBy", request.ReceivedBy ?? string.Empty);
                            await cmd.ExecuteNonQueryAsync(cancellationToken);
                        }

                        var updateQuery = @"UPDATE DWB_DATA SET MODIFIED_DATE=GETDATE(), DELIVERY_TIME=GETDATE(), 
                                          DELIVERY_BRN=DESTINATION WHERE DWBNO=@dwbno";
                        using (var cmd = new SqlCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@dwbno", request.Dwbno);
                            await cmd.ExecuteNonQueryAsync(cancellationToken);
                        }

                        await transaction.CommitAsync(cancellationToken);
                        return new PackagingIssueReceiveSubmitResponse { success = true, message = "Received Successfully !!" };
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
                    }
                }
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }
        }

        private async Task<DataTable> GetDataTableAsync(string sql, CancellationToken cancellationToken, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            var conn = _context.Database.GetDbConnection();
            var wasOpen = conn.State == ConnectionState.Open;

            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    if (parameters != null)
                    {
                        foreach (var p in parameters) cmd.Parameters.Add(p);
                    }
                    if (!wasOpen) await conn.OpenAsync(cancellationToken);
                    using (var da = new SqlDataAdapter((SqlCommand)cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            finally
            {
                if (!wasOpen && conn.State == ConnectionState.Open)
                {
                    await conn.CloseAsync();
                }
            }

            return dt;
        }
    }
}
