using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class AddChallanToTcsCommandHandler : IRequestHandler<AddChallanToTcsCommand, AddChallanToTcsResult>
    {
        private readonly ERPContext _context;

        public AddChallanToTcsCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<AddChallanToTcsResult> Handle(AddChallanToTcsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.ChallanNo))
                    return Fail("Validate : Please Enter Challan No !");

                if (string.IsNullOrWhiteSpace(request.TcsNo))
                    return Fail("Validate : Please Enter TCS No !");

                var alreadyMapped = await ExistsAsync(@"
            SELECT 1
            FROM MnfHeader
            WHERE MnfHdrId = @challan
              AND RefNo IS NOT NULL
        ", request);

                if (alreadyMapped)
                    return Fail("Validate : Challan is already in another TCS !");

                var isFtl = await ExistsAsync(@"
            SELECT 1
            FROM MnfHeader mh
            WHERE mh.MnfHdrId = @challan
              AND EXISTS (
                  SELECT 1
                  FROM TBLMNFDETAIL b
                  JOIN DWB_DATA c ON b.DWBNO = c.DWBNO
                  WHERE b.MNFHDRID = mh.MNFHDRID
                    AND c.PRODUCT_CODE = 'FTL'
              )
        ", request);

                if (isFtl)
                    return Fail("Validate : FTL Challan can not be add in Vinsum TCS !!!");

                var vehicleCount = await ScalarAsync<int>(@"
            SELECT COUNT(DISTINCT VHL) FROM (
                SELECT LorryId VHL FROM MnfHeader WHERE MnfHdrId = @challan
                UNION
                SELECT Vehicle_No VHL FROM TCS_ENTRY WHERE TCS_NO = @tcs
            ) X
        ", request);

                if (vehicleCount > 1)
                    return Fail("Validate : Vehicle Mismatch of Challan and TCS !!!");

                var routeMatch = await ScalarAsync<int>(@"
            SELECT COUNT(1)
            FROM MnfHeader HDR
            WHERE HDR.MnfHdrId = @challan
              AND EXISTS (
                  SELECT 1 FROM TCS_ENTRY TCS
                  WHERE TCS.TCS_NO = @tcs
                    AND HDR.FromBrn IN (TCS.Origin, TCS.Via1, TCS.Via2, TCS.Via3, TCS.Via4, TCS.Via5)
                    AND HDR.ToBrn   IN (TCS.Destination, TCS.Via1, TCS.Via2, TCS.Via3, TCS.Via4, TCS.Via5)
              )
        ", request);

                if (routeMatch == 0)
                    return Fail("Validate : From Branch & To Branch Mismatch of Challan & TCS !!!");

                await _context.Database.ExecuteSqlRawAsync(@"
            UPDATE MnfHeader
            SET RefNo = @tcs
            WHERE MnfHdrId = @challan
        ",
                new SqlParameter("@tcs", request.TcsNo),
                new SqlParameter("@challan", request.ChallanNo));

                return new AddChallanToTcsResult
                {
                    Success = true,
                    Message = "Updated Successfully!!"
                };
            }
            catch (Exception ex)
            {
                var msg = ex.Message
                    .Replace("'", "")
                    .Replace("\"", "'")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n");

                return new AddChallanToTcsResult
                {
                    Success = false,
                    Message = msg
                };
            }
        }

        private async Task<bool> ExistsAsync(string sql, AddChallanToTcsCommand r)
            => (await ScalarAsync<int>(sql, r)) > 0;

        private async Task<T> ScalarAsync<T>(string sql, AddChallanToTcsCommand r)
            => await _context.Database
                .SqlQueryRaw<T>(
                    sql,
                    new SqlParameter("@challan", r.ChallanNo),
                    new SqlParameter("@tcs", r.TcsNo))
                .SingleAsync();

        private static AddChallanToTcsResult Fail(string msg)
            => new() { Success = false, Message = msg };
    }
}
