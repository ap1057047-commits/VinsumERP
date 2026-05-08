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
    public class PackagingWareHouseOutHandler :
        IRequestHandler<GetPackagingFromCustomersQuery, List<CustomerOptionDto>>,
        IRequestHandler<GetPackagingToCustomersQuery, List<CustomerOptionDto>>,
        IRequestHandler<GetPartsQuery, List<PartOptionDto>>,
        IRequestHandler<GetPackagingKitDetailsQuery, List<KitDetailDto>>,
        IRequestHandler<CheckStockQuery, StockCheckDto>,
        IRequestHandler<SubmitPackagingWareHouseOutCommand, PackagingWareHouseOutSubmitResponse>
    {
        private readonly ERPContext _context;

        public PackagingWareHouseOutHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerOptionDto>> Handle(GetPackagingFromCustomersQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT DISTINCT A.BRANCH +' > '+CAST(A.CUSTOMER_CODE AS VARCHAR) +' > '+ A.CUSTOMER_NAME TEXT,
                        A.CUSTOMER_CODE VAL  
                        FROM CUSTOMER A 
                        JOIN CUST_PORTAL_LOGIN C ON (A.CORP_CUST_CODE=C.CORP_CUST_CODE)
                        JOIN AXPVINSUM.DBO.RPE_FLOW_MASTER B ON (A.CUSTOMER_CODE=B.FROM_CUSTOMER AND B.DIVISION='VINSUM')
                        ORDER BY 1";

            var dt = await GetDataTableAsync(sql, cancellationToken);
            return ConvertToList<CustomerOptionDto>(dt);
        }

        public async Task<List<CustomerOptionDto>> Handle(GetPackagingToCustomersQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT DISTINCT D.BRANCH +' > '+CAST(D.CUSTOMER_CODE AS VARCHAR) +' > '+ D.CUSTOMER_NAME TEXT,
                        D.CUSTOMER_CODE VAL 
                        FROM CUST_PORTAL_LOGIN A 
                        JOIN CUSTOMER B ON (A.CORP_CUST_CODE=B.CORP_CUST_CODE AND B.CUSTOMER_CODE=@fromCustomer)
                        JOIN AXPVINSUM.DBO.RPE_FLOW_MASTER C ON (B.CUSTOMER_CODE=C.FROM_CUSTOMER AND C.DIVISION='VINSUM')
                        JOIN CUSTOMER D ON (C.TO_CUSTOMER=D.CUSTOMER_CODE)";

            var dt = await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@fromCustomer", request.FromCustomer));
            return ConvertToList<CustomerOptionDto>(dt);
        }

        public async Task<List<PartOptionDto>> Handle(GetPartsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT CAST(PART_NAME AS VARCHAR)+' > '+SUBSTRING(FLOW_ID, (P4.POS)+1,100 ) AS TEXT,FLOW_ID VAL
                        FROM AXPVINSUM.DBO.RPE_FLOW_MASTER
                        CROSS APPLY (SELECT (CHARINDEX('/', FLOW_ID))) AS P1(POS)
                        CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P1.POS + 1))) AS P2(POS)
                        CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P2.POS + 1))) AS P3(POS)
                        CROSS APPLY (SELECT (CHARINDEX('/',FLOW_ID , P3.POS + 1))) AS P4(POS) 
                        WHERE FROM_CUSTOMER=@fromCustomer AND TO_CUSTOMER=@toCustomer";

            var dt = await GetDataTableAsync(sql, cancellationToken,
                new SqlParameter("@fromCustomer", request.FromCustomer),
                new SqlParameter("@toCustomer", request.ToCustomer));
            return ConvertToList<PartOptionDto>(dt);
        }

        public async Task<List<KitDetailDto>> Handle(GetPackagingKitDetailsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT DISTINCT B.KIT_TYPE [KIT_TYPE],C.RPE_TYPE [RPE_TYPE],B.QTY,
                        CAST(C.OUTER_LENGTH AS VARCHAR)+' * '+CAST(C.OUTER_BREADTH AS VARCHAR)+' * '+CAST(C.OUTER_HEIGHT AS VARCHAR) [LBH]
                        FROM AXPVINSUM.DBO.RPE_FLOW_MASTER A 
                        JOIN AXPVINSUM.DBO.RPE_KIT_MASTER B ON (A.RPE_KIT_ID=B.KIT_SYSTEM_ID AND A.DIVISION='VINSUM')
                        JOIN AXPVINSUM.DBO.RPE_ID_MASTER C ON (B.RPE_SYSTEM_ID=C.RPE_SYSTEM_ID)
                        WHERE A.FLOW_ID=@flowId";

            var dt = await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@flowId", request.FlowId));
            return ConvertToList<KitDetailDto>(dt);
        }

        public async Task<StockCheckDto> Handle(CheckStockQuery request, CancellationToken cancellationToken)
        {
            var sql = @"DECLARE @FlowSysteID int=cast(left(right(@flowId,6),4) as int);
                        DECLARE @FlowSystePartID int=cast(right(@flowId,2) as int);
                        exec getNodeStockForEntry @FlowSysteID,@FlowSystePartID,'WAREHOUSE'";

            var dt = await GetDataTableAsync(sql, cancellationToken, new SqlParameter("@flowId", request.FlowId));

            if (dt.Rows.Count > 0)
            {
                return new StockCheckDto { availableQty = dt.Rows[0][0] };
            }
            return new StockCheckDto { availableQty = 0 };
        }

        public async Task<PackagingWareHouseOutSubmitResponse> Handle(SubmitPackagingWareHouseOutCommand request, CancellationToken cancellationToken)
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
                        // Insert header
                        var headerQuery = @"INSERT INTO WAREHOUSE_OUT_HEADER (From_Customer,To_Customer,Challan_No,Out_Date,CREATED_ON)
                                          VALUES (@fromCustomer,@toCustomer,@challanNo,@outDate,GETDATE());
                                          SELECT CAST(SCOPE_IDENTITY() AS INT)";
                        int requestNo;
                        using (var cmd = new SqlCommand(headerQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@fromCustomer", request.FromCustomer);
                            cmd.Parameters.AddWithValue("@toCustomer", request.ToCustomer);
                            cmd.Parameters.AddWithValue("@challanNo", request.ChallanNo);
                            cmd.Parameters.AddWithValue("@outDate", request.OutDate);
                            requestNo = (int)await cmd.ExecuteScalarAsync(cancellationToken);
                        }

                        // Insert details
                        foreach (var part in request.Parts)
                        {
                            var detailQuery = @"INSERT INTO WAREHOUSE_OUT_DETAIL (REQUEST_NO,Part_Name,Flow_Id,Qty)
                                              VALUES (@requestNo,@partName,@flowId,@qty)";
                            using (var cmd = new SqlCommand(detailQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@requestNo", requestNo);
                                cmd.Parameters.AddWithValue("@partName", part.PartName);
                                cmd.Parameters.AddWithValue("@flowId", part.FlowId);
                                cmd.Parameters.AddWithValue("@qty", part.Quantity);
                                await cmd.ExecuteNonQueryAsync(cancellationToken);
                            }
                        }

                        await transaction.CommitAsync(cancellationToken);
                        return new PackagingWareHouseOutSubmitResponse { success = true, message = "Saved Successfully!!" };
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

        private List<T> ConvertToList<T>(DataTable dt) where T : new()
        {
            var list = new List<T>();
            var properties = typeof(T).GetProperties();

            foreach (DataRow row in dt.Rows)
            {
                var obj = new T();
                foreach (var prop in properties)
                {
                    if (dt.Columns.Contains(prop.Name))
                    {
                        var value = row[prop.Name];
                        if (value != DBNull.Value)
                        {
                            prop.SetValue(obj, Convert.ChangeType(value, prop.PropertyType));
                        }
                    }
                }
                list.Add(obj);
            }

            return list;
        }
    }
}
