using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ERP.Application.Handlers
{
    public class ReceiveChallanHandler : IRequestHandler<ReceiveChallan, bool>
    {
        private readonly ERPContext _context;

        public ReceiveChallanHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(
            ReceiveChallan command,
            CancellationToken cancellationToken)
        {
            using var connection = _context.Database.GetDbConnection();
            await connection.OpenAsync(cancellationToken);
            using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var req = command.Request;

                foreach (var line in req.Lines)
                {
                    if (!line.IsSelected)
                        continue;

                    using var cmd = connection.CreateCommand();
                    cmd.Transaction = transaction.GetDbTransaction();
                    cmd.CommandText = @"
update tblMnfDetail
set Ack_Ind='Y',
    Modified_By='" + req.UserCode + @"',
    Modified_On=getdate(),
    Remarks='" + line.Remark + @"'
where MnfHdrId=" + line.MnfHdrId + @" and Dwbno=" + line.DwbNo;

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                using (var cmd = connection.CreateCommand())
                {
                    cmd.Transaction = transaction.GetDbTransaction();
                    cmd.CommandText = @"
update MnfHeader
set Ack_Ind='Y',
    Ack_By='" + req.UserCode + @"',
    Ack_Date=getdate(),
    Ack_Time=getdate(),
    Modified_By='" + req.UserCode + @"',
    Modified_On=getdate(),
    RecvRemarks='" + req.ReceiveRemark + @"'
where MnfHdrId=" + req.ChallanNo;

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
