using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Commands.LocalChallan;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers.LocalChallan
{
    public class CreateLocalChallanHandler
        : IRequestHandler<CreateLocalChallanCommand, string>
    {
        private readonly ERPContext _context;

        public CreateLocalChallanHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<string> Handle(
            CreateLocalChallanCommand command,
            CancellationToken cancellationToken)
        {
            var r = command.Request;

            using var tx = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var pcs = r.Dockets.Sum(x => x.Pcs);
                var wt = r.Dockets.Sum(x => x.Weight);

                var headerSql = @"
INSERT INTO MnfHeader
(FromBrn,ToBrn,ManifestType,ManifestDate,ManifestPcs,ManifestWeight,
 Entry_By,Entry_On,Ack_Ind,LorryId,Mode,Remarks,Opening_km)
VALUES
(@from,@to,'LC',@date,@pcs,@wt,@user,GETDATE(),
 'N',@vehicle,'ROAD',@remarks,@km);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                var mnfId = await _context.Database
                    .SqlQueryRaw<int>(
                        headerSql,
                        new SqlParameter("@from", r.FromBranch),
                        new SqlParameter("@to", r.ToBranch),
                        new SqlParameter("@date", r.ManifestDate),
                        new SqlParameter("@pcs", pcs),
                        new SqlParameter("@wt", wt),
                        new SqlParameter("@user", r.UserCode),
                        new SqlParameter("@vehicle", r.VehicleNo),
                        new SqlParameter("@remarks", r.Remarks),
                        new SqlParameter("@km", r.OpeningKm))
                    .SingleAsync(cancellationToken);

                foreach (var d in r.Dockets)
                {
                    await _context.Database.ExecuteSqlRawAsync(@"
INSERT INTO tblMnfDetail
(MnfHdrId,Dwbno,FromBranch,ToBrn,pcs,weight,Ack_Ind,Created_By,Created_On)
VALUES
(@id,@dwb,@from,@to,@pcs,@wt,'N',@user,GETDATE())",
                        new SqlParameter("@id", mnfId),
                        new SqlParameter("@dwb", d.DwbNo),
                        new SqlParameter("@from", d.Origin),
                        new SqlParameter("@to", d.Destination),
                        new SqlParameter("@pcs", d.Pcs),
                        new SqlParameter("@wt", d.Weight),
                        new SqlParameter("@user", r.UserCode));
                }

                await tx.CommitAsync(cancellationToken);
                return mnfId.ToString();
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
