using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ERP.Application.Handlers
{
    public class UpdateStationaryHandler
        : IRequestHandler<UpdateStationaryCommand, string>
    {
        private readonly ERPContext _db;

        public UpdateStationaryHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<string> Handle(
            UpdateStationaryCommand req,
            CancellationToken ct)
        {
            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);

            using var tran = await conn.BeginTransactionAsync(ct);

            try
            {
                const string selectSql = @"
                    SELECT 
                        From_Series,
                        To_Series,
                        (To_Series-From_Series+1) AS Quantity,
                        (SELECT COUNT(*) 
                         FROM Stationary_Dtl 
                         WHERE LRNUMBER BETWEEN From_Series AND To_Series 
                         AND IsActive='N') AS Used,
                        Received_Branch
                    FROM Stationery_Allocation
                    WHERE bookletNo = @BookletNo";

                using var selectCmd = conn.CreateCommand();
                selectCmd.Transaction = tran;
                selectCmd.CommandText = selectSql;

                var pBooklet = selectCmd.CreateParameter();
                pBooklet.ParameterName = "@BookletNo";
                pBooklet.Value = req.BookletNo;
                selectCmd.Parameters.Add(pBooklet);

                using var rdr = await selectCmd.ExecuteReaderAsync(ct);

                if (!await rdr.ReadAsync(ct))
                    throw new Exception("Validation: Invalid Docket!");

                int usedQty = Convert.ToInt32(rdr["Used"]);
                int totalQty = Convert.ToInt32(rdr["Quantity"]);

                rdr.Close();

                if (req.UserBranch != "GGCO" &&
                    req.UserBranch != "SCRP")
                    throw new Exception("Validation : Your Branch Is Not Eligable For Sationary Update !");

                if (usedQty != 0)
                    throw new Exception("Validation : Stationary in this Statement is already Used. ! You can not Modify it !");

                if (totalQty != 50)
                    throw new Exception("Validation : Quantity should be 50 !");

                if (req.FromSeries.Length != 8 ||
                    req.ToSeries.Length != 8)
                    throw new Exception("Validation : Please Check Docket Series Length (8 digits)!");

                if (!req.BranchPrefix!.Equals(req.FromSeries.Substring(0, 2)) ||
                    !req.BranchPrefix!.Equals(req.ToSeries.Substring(0, 2)))
                    throw new Exception(
                        $"Validation : Please Check Docket Series ! Or Fill Correct Branch Docket Series Start with {req.BranchPrefix} !"
                    );

                var fromSuffix = req.FromSeries.Substring(6, 2);
                var toSuffix = req.ToSeries.Substring(6, 2);

                bool validRange =
                    (fromSuffix == "01" && toSuffix == "50") ||
                    (fromSuffix == "51" && toSuffix == "00");

                if (!validRange)
                    throw new Exception(
                        "Validation : Invalid Docket Series (ex: 01 to 50 / 51 to 100) !"
                    );

                var commands = new[]
                {
                    @"INSERT INTO Stationary_Dtl_History
                      SELECT * FROM stationary_dtl WHERE ID=@BookletNo",

                    @"DELETE FROM stationary_dtl
                      WHERE ID=@BookletNo",

                    @"INSERT INTO Stationery_Allocation_History
                      SELECT * FROM Stationery_Allocation
                      WHERE bookletNo=@BookletNo",

                    @"UPDATE Stationery_Allocation
                      SET To_Location=@Branch,
                          From_Series=@FromSeries,
                          To_Series=@ToSeries,
                          STATUS='N',
                          received_branch=NULL,
                          Modified_By=@UserCode,
                          Modified_On=GETDATE(),
                          StationaryType=@StationaryType
                      WHERE bookletNo=@BookletNo",

                    @"UPDATE Stationery_Allocation
                      SET Dispatch_Date=GETDATE()
                      WHERE bookletNo=@BookletNo
                        AND Dispatch_Date IS NULL"
                };

                foreach (var sql in commands)
                {
                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = tran;
                    cmd.CommandText = sql;

                    Add(cmd, "@BookletNo", req.BookletNo);
                    Add(cmd, "@Branch", req.IssueBranch);
                    Add(cmd, "@FromSeries", req.FromSeries);
                    Add(cmd, "@ToSeries", req.ToSeries);
                    Add(cmd, "@UserCode", req.UserCode);
                    Add(cmd, "@StationaryType", req.StationaryType ?? "");

                    await cmd.ExecuteNonQueryAsync(ct);
                }

                await tran.CommitAsync(ct);
                return "Updated Successfully!";
            }
            catch
            {
                await tran.RollbackAsync(ct);
                throw;
            }
        }

        private static void Add(DbCommand cmd, string name, object value)
        {
            var p = cmd.CreateParameter();
            p.ParameterName = name;
            p.Value = value;
            cmd.Parameters.Add(p);
        }
    }
}
