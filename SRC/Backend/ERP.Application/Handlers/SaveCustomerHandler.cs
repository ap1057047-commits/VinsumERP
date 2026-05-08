using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SaveCustomerHandler : IRequestHandler<SaveCustomerCommand, bool>
    {
        private readonly ERPContext _db;

        public SaveCustomerHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<bool> Handle(SaveCustomerCommand r, CancellationToken ct)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                if (string.IsNullOrWhiteSpace(r.CustomerName))
                    throw new Exception("Customer Name Required!");

                if (string.IsNullOrWhiteSpace(r.Branch))
                    throw new Exception("Branch Required!");

                if (string.IsNullOrWhiteSpace(r.Type))
                    throw new Exception("Customer Type Required!");

                if (string.IsNullOrWhiteSpace(r.Country)
                 || string.IsNullOrWhiteSpace(r.State)
                 || string.IsNullOrWhiteSpace(r.City)
                 || r.PinCode == null)
                    throw new Exception("Please select complete address!");

                if (r.Mode == "NEW")
                {
                    var dupSql = @"
                    SELECT COUNT(1)
                    FROM Customer
                    WHERE CUSTOMER_NAME = {0}
                      AND BRANCH = {1}";

                    var dupCount = await _db.Database
                        .SqlQueryRaw<int>(
                            dupSql,
                            r.CustomerName,
                            r.Branch)
                        .FirstAsync(ct);

                    if (dupCount > 0)
                        throw new Exception("Customer Already Exists!");

                    var insertSql = @"
                    INSERT INTO Customer
                    (
                     ID, BRANCH, CUSTOMER_NAME, TYPE,
                     PAN_NUMBER, GSTIN, TAX_APPLICABLE,
                     ADDRESS, CITY, STATE, PIN_CODE, COUNTRY,
                     E_MAIL1, MOBILE_NO1,
                     IsActive,
                     Created_By, Created_On,
                     BillPartyStatus, CFT, FCM_Flag, OutstaningMailFlag
                    )
                    VALUES
                    (
                     1, {0}, {1}, {2},
                     {3}, {4}, 'Y',
                     {5}, {6}, {7}, {8}, {9},
                     {10}, {11},
                     'Y',
                     {12}, GETDATE(),
                     'N', 0, 'N', 'N'
                    )";

                    await _db.Database.ExecuteSqlRawAsync(
                        insertSql,
                        r.Branch,
                        r.CustomerName,
                        r.Type,
                        r.PanNumber,
                        r.GstNumber,
                        r.Address,
                        r.City,
                        r.State,
                        r.PinCode,
                        r.Country,
                        r.Email,
                        r.MobileNo,
                        r.UserCode,
                        ct);
                }
                else
                {
                    if (r.CustomerCode == null)
                        throw new Exception("Customer Code Required!");

                    var updateSql = @"
                    UPDATE Customer
                    SET
                     CUSTOMER_NAME = {0},
                     TYPE          = {1},
                     PAN_NUMBER    = {2},
                     GSTIN         = {3},
                     ADDRESS       = {4},
                     CITY          = {5},
                     STATE         = {6},
                     PIN_CODE      = {7},
                     COUNTRY       = {8},
                     E_MAIL1       = {9},
                     MOBILE_NO1    = {10},
                     IsActive      = {11},
                     Modified_By  = {12},
                     Modified_On  = GETDATE()
                    WHERE CUSTOMER_CODE = {13}";

                    await _db.Database.ExecuteSqlRawAsync(
                        updateSql,
                        r.CustomerName,
                        r.Type,
                        r.PanNumber,
                        r.GstNumber,
                        r.Address,
                        r.City,
                        r.State,
                        r.PinCode,
                        r.Country,
                        r.Email,
                        r.MobileNo,
                        r.IsActive,
                        r.UserCode,
                        r.CustomerCode,
                        ct);
                }

                await tx.CommitAsync(ct);
                return true;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
