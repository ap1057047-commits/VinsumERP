using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class ManifestDetailsHandler : IRequestHandler<GetManifestDetailsQuery, List<ManifestDetail>>,
        IRequestHandler<RemoveDocketsFromChallanCommand, CommonResponse>
    {
        private readonly ERPContext _context;

        public ManifestDetailsHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<ManifestDetail>> Handle(GetManifestDetailsQuery request, CancellationToken cancellationToken)
        {


            // We use parameterized queries to prevent SQL Injection
            var sql = @"SELECT A.MnfHdrId, A.Dwbno, A.FromBranch, A.ToBrn ToBranch, A.Created_On, A.Weight 
                    FROM Tblmnfdetail A 
                    JOIN MnfHeader B ON A.MnfHdrId = B.MnfHdrId 
                    WHERE A.MnfHdrId ='" + request.ChallanId + "' ";

            return await _context.Database
                 .SqlQueryRaw<ManifestDetail>(sql)
                 .ToListAsync(cancellationToken);
        }



        public async Task<CommonResponse> Handle(RemoveDocketsFromChallanCommand request, CancellationToken cancellationToken)
        {


            CommonResponse response = new CommonResponse();

            try
            {
                // 1. Prepare the DataTable for the Table-Valued Parameter
                var dt = new DataTable();
                dt.Columns.Add("DwbNo", typeof(string));
                foreach (var dkt in request.SelectedDockets)
                {
                    dt.Rows.Add(dkt);
                }

                // using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                using (var conn = _context.Database.GetDbConnection())
                {

                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "sp_RemoveDocketsFromChallan";

                    cmd.Parameters.Add(new SqlParameter("@ChallanID", request.ChallanId));                     

                    var tvpParam = new SqlParameter("@SelectedDockets", dt);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.DocketToBeDeleteFromChallan";
                    cmd.Parameters.Add(tvpParam);



                    await conn.OpenAsync(cancellationToken);

                    await cmd.ExecuteScalarAsync(cancellationToken);
                    response.IsSuccess = true;
                    response.Message = "Docket removed from challan successfully";
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();


            }


            return response;
        }



    }
}
