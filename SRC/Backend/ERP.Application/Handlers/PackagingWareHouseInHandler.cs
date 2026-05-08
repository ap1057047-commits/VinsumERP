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
    public class PackagingWareHouseInHandler :
        IRequestHandler<GetPackagingCustomersQuery, List<CustomerOptionDto>>,
        IRequestHandler<GetPackagingInvoicesQuery, List<Dictionary<string, object>>>,
        IRequestHandler<SubmitPackagingWareHouseInCommand, PackagingWareHouseInSubmitResponse>
    {
        private readonly ERPContext _context;

        public PackagingWareHouseInHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerOptionDto>> Handle(GetPackagingCustomersQuery request, CancellationToken cancellationToken)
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

        public async Task<List<Dictionary<string, object>>> Handle(GetPackagingInvoicesQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT TH.Request_No,TH.INVOICE_NO Challan_No,FORMAT(TH.TRANSFER_OUT_DATE,'dd-MMM-yyyy') OUT_DATE,TD.Part_Name,
                        CAST(FC.CUSTOMER_CODE AS VARCHAR)+' - '+FC.CUSTOMER_NAME FROM_CUSTOMER
                        ,CAST(TC.CUSTOMER_CODE AS VARCHAR)+' - '+TC.CUSTOMER_NAME TO_CUSTOMER 
                        FROM TRANSFEROUT_HEADER TH
                        JOIN TRANSFEROUT_DETAIL TD ON (TD.REQUEST_NO=TH.REQUEST_NO)
                        JOIN CUSTOMER FC ON (TH.FROM_CUSTOMER=FC.CUSTOMER_CODE)
                        JOIN CUSTOMER TC ON (TH.TO_CUSTOMER=TC.CUSTOMER_CODE)
                        JOIN CUST_PORTAL_LOGIN C WITH(NOLOCK) ON (FC.CORP_CUST_CODE=C.CORP_CUST_CODE AND C.LOGIN_ID=@customerId)
                        WHERE TD.GRN_NUMBER IS NULL and TH.TRANSFER_OUT_DATE BETWEEN @fromDate AND @toDate 
                        ORDER BY 1";

            var dt = await GetDataTableAsync(sql, cancellationToken,
                new SqlParameter("@customerId", request.CustomerId ?? string.Empty),
                new SqlParameter("@fromDate", request.FromDate),
                new SqlParameter("@toDate", request.ToDate));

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

        public async Task<PackagingWareHouseInSubmitResponse> Handle(SubmitPackagingWareHouseInCommand request, CancellationToken cancellationToken)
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
                        foreach (var entry in request.Entries)
                        {
                            if (string.IsNullOrWhiteSpace(entry.GrnNumber) || string.IsNullOrWhiteSpace(entry.GrnDate))
                                continue;

                            var query = @"UPDATE TRANSFEROUT_DETAIL SET GRN_NUMBER=@grnNumber,GRN_DATE=@grnDate,GRNEntryOn=GETDATE() 
                                        WHERE REQUEST_NO=@requestNo";
                            using (var cmd = new SqlCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@grnNumber", entry.GrnNumber);
                                cmd.Parameters.AddWithValue("@grnDate", entry.GrnDate);
                                cmd.Parameters.AddWithValue("@requestNo", entry.RequestNo);
                                await cmd.ExecuteNonQueryAsync(cancellationToken);
                            }
                        }

                        await transaction.CommitAsync(cancellationToken);
                        return new PackagingWareHouseInSubmitResponse { success = true, message = "Saved Successfully!!" };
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
