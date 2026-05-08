using Azure.Core;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Net;

namespace ERP.Application.Handlers
{
    public class StationaryAllocationHandler : IRequestHandler<GetDispatchBranchDetailsQuery, List<DispatchBranchList>>,
        IRequestHandler<StationaryAllocationCommand, CommonResponse>
    {

        private readonly ERPContext _context;

        public StationaryAllocationHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<DispatchBranchList>> Handle(GetDispatchBranchDetailsQuery request, CancellationToken cancellationToken)
        {
            var sql = @"SELECT  Branch_Code branchcode, Branch_name branchname, DocketStartingCode branchprefix  
            FROM Branch_Master where isactive='Y' AND DocketStartingCode IS NOT NULL ORDER BY 1,2";

            return await _context.Database
                .SqlQueryRaw<DispatchBranchList>(sql)
                .ToListAsync(cancellationToken);
        }


        public async Task<CommonResponse> Handle(StationaryAllocationCommand req,
           CancellationToken ct)
        {
            var conn = _context.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            var tran = await conn.BeginTransactionAsync(ct);
            CommonResponse response = new CommonResponse();
            try
            {




                using var cmd = conn.CreateCommand();
                cmd.CommandText = "sp_ValidateStationeryAllocation";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Transaction = tran;


                cmd.Parameters.Add(new SqlParameter("@BookletNo", req.request.BookletNo));
                cmd.Parameters.Add(new SqlParameter("@UserBranch", req.request.UserBranch));
                cmd.Parameters.Add(new SqlParameter("@FromSeries", req.request.FromSeries));
                cmd.Parameters.Add(new SqlParameter("@ToSeries", req.request.ToSeries));
                cmd.Parameters.Add(new SqlParameter("@BranchPrefix", req.request.BranchPrefix));



                var result = await cmd.ExecuteScalarAsync(ct);

                if (result != null && Convert.ToBoolean(result) == true)
                {


                    using var updatecmd = conn.CreateCommand();
                    updatecmd.CommandText = "sp_UpdateStationeryAllocation";
                    updatecmd.CommandType = CommandType.StoredProcedure;
                    updatecmd.Transaction = tran;
                    updatecmd.Parameters.Add(new SqlParameter("@BookletNo", req.request.BookletNo));
                    updatecmd.Parameters.Add(new SqlParameter("@Branch", req.request.IssueBranch));
                    updatecmd.Parameters.Add(new SqlParameter("@FromSeries", req.request.FromSeries));
                    updatecmd.Parameters.Add(new SqlParameter("@ToSeries", req.request.ToSeries));
                    updatecmd.Parameters.Add(new SqlParameter("@UserCode", req.request.UserCode));
                    updatecmd.Parameters.Add(new SqlParameter("@StationaryType", req.request.StationaryType));

                    var resulta = await cmd.ExecuteScalarAsync(ct);
                    await tran.CommitAsync(ct);
                }
                response.IsSuccess = true;
                response.Message = "Stationary Allocated Successfully";
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync(ct);
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();

            }
            return response;
        }






    }
}
