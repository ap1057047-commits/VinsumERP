using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    internal class SaveDispatchedTCSHandler : IRequestHandler<SaveDispatchedTCSCommand, int>
    {
        private readonly ERPContext _context;

        public SaveDispatchedTCSHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(SaveDispatchedTCSCommand request, CancellationToken cancellationToken)
        {
            // 1. Prepare the DataTable for the TVP
            DataTable tcsTable = new DataTable();
            tcsTable.Columns.Add("TCS_NO", typeof(string));
            foreach (var no in request.TcsNumbers)
            {
                tcsTable.Rows.Add(no);
            }
           

            using (var conn = _context.Database.GetDbConnection())
            {
               


                {

                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "save_dispatched_tcs_details";

                    // Standard Parameters

                     

                    cmd.Parameters.Add(new SqlParameter("@DispatchMode", request.DispatchMode));
                    cmd.Parameters.Add(new SqlParameter("@CourierName", request.CourierName));
                    cmd.Parameters.Add(new SqlParameter("@CourierNo", request.CourierNo));
                    cmd.Parameters.Add(new SqlParameter("@DispatchDate", request.DispatchDate));
                    cmd.Parameters.Add(new SqlParameter("@OriginBranch", request.OriginBranch));
                    cmd.Parameters.Add(new SqlParameter("@ToBranch", request.ToBranch));
                    cmd.Parameters.Add(new SqlParameter("@UserCode", request.UserCode));

                    // Table-Valued Parameter (TVP)
                    var tvpParam = new SqlParameter("@TCSNumbers", tcsTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.Dispatched_TCS_List_Type";
                    cmd.Parameters.Add(tvpParam);

                    await conn.OpenAsync(cancellationToken);

                    // Execute and get the New Dispatch ID
                    var result = await cmd.ExecuteScalarAsync(cancellationToken);
                    return Convert.ToInt32(result);
                }
            }
        }
    
    }
}
