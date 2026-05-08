using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Application.Handlers
{
    public class BranchInOutWeightHandler : IRequestHandler<GetBranchInOutWeightReportQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public BranchInOutWeightHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetBranchInOutWeightReportQuery request, CancellationToken cancellationToken)
        {
            string sql;
            if (string.Equals(request.BranchType, "CRPRT", StringComparison.OrdinalIgnoreCase))
            {
                sql = @";WITH MNF AS
            (
            SELECT DISTINCT  MNF.MnfHdrId, MNF.FromBrn, MNF.ToBrn, MNF.ManifestDate, MNF.ManifestWeight, MNF.ManifestPcs, CAST(MNF.Entry_On AS DATE) Entry_On
            ,ISNULL(MNF.Ack_Ind,'N') Ack_Ind, CAST(MNF.Ack_Date AS DATE) Ack_Date, MNF.LorryId, MNF.ManifestType
            FROM MnfHeader MNF
            WHERE MNF.LorryId NOT LIKE 'DATA%' AND
            (CAST(MNF.Entry_On AS DATE) BETWEEN @fromDate AND @toDate OR CAST(MNF.Ack_Date AS DATE) BETWEEN @fromDate AND @toDate) AND MNF.Mode='ROAD'
            and mnf.mnfhdrid not in (select mnfhdrid from tblmnfdetail where dwbno in (select dwbno from dwb_data where PRODUCT_CODE='FTL'))
            )

            SELECT BM.NEW_ZONE Zone,BM.Branch_Code Branch,  
            InWeight= (SELECT CAST(SUM(MNF.ManifestWeight)/1000 AS DECIMAL(18,2)) FROM MNF WHERE MNF.ToBrn=BM.Branch_Code AND MNF.Ack_Date
            BETWEEN @fromDate AND @toDate AND MNF.Ack_Ind='Y')
            ,OutWeight= (SELECT CAST(SUM(MNF.ManifestWeight)/1000 AS DECIMAL(18,2)) FROM MNF WHERE MNF.FromBrn=BM.Branch_Code AND MNF.Entry_On
            BETWEEN @fromDate AND @toDate)
            FROM BRANCH_MASTER BM WHERE BM.IsActive='Y' and BM.Branch_Code<>'ggco'
            Order by 1,2";
            }
            else
            {
                sql = @";WITH MNF AS
            (
            SELECT DISTINCT  MNF.MnfHdrId, MNF.FromBrn, MNF.ToBrn, MNF.ManifestDate, MNF.ManifestWeight, MNF.ManifestPcs, CAST(MNF.Entry_On AS DATE) Entry_On
            ,ISNULL(MNF.Ack_Ind,'N') Ack_Ind, CAST(MNF.Ack_Date AS DATE) Ack_Date, MNF.LorryId, MNF.ManifestType
            FROM MnfHeader MNF
            WHERE MNF.LorryId NOT LIKE 'DATA%' AND
            (CAST(MNF.Entry_On AS DATE) BETWEEN @fromDate AND @toDate OR CAST(MNF.Ack_Date AS DATE) BETWEEN @fromDate AND @toDate) AND MNF.Mode='ROAD'
            and mnf.mnfhdrid not in (select mnfhdrid from tblmnfdetail where dwbno in (select dwbno from dwb_data where PRODUCT_CODE='FTL'))
            )

            SELECT BM.NEW_ZONE Zone,BM.Branch_Code Branch,  
            InWeight= (SELECT CAST(SUM(MNF.ManifestWeight)/1000 AS DECIMAL(18,2)) FROM MNF WHERE MNF.ToBrn=BM.Branch_Code AND MNF.Ack_Date
            BETWEEN @fromDate AND @toDate AND MNF.Ack_Ind='Y')
            ,OutWeight= (SELECT CAST(SUM(MNF.ManifestWeight)/1000 AS DECIMAL(18,2)) FROM MNF WHERE MNF.FromBrn=BM.Branch_Code AND MNF.Entry_On
            BETWEEN @fromDate AND @toDate)
            FROM BRANCH_MASTER BM WHERE BM.IsActive='Y' and BM.Branch_Code=@branch
            Order by 1,2";
            }

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@fromDate", request.FromDate),
                new SqlParameter("@toDate", request.ToDate)
            };

            if (!string.Equals(request.BranchType, "CRPRT", StringComparison.OrdinalIgnoreCase))
            {
                parameters.Add(new SqlParameter("@branch", request.Branch ?? string.Empty));
            }

            var dt = await GetDataTableAsync(sql, cancellationToken, parameters.ToArray());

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
