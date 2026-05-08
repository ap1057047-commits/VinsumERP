using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class SaveCsCodeRequestHandler : IRequestHandler<SaveCsCodeRequestCommand, bool>
    {
        private readonly ERPContext _db;

        public SaveCsCodeRequestHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<bool> Handle(SaveCsCodeRequestCommand r, CancellationToken ct)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            try
            {
                if (string.IsNullOrEmpty(r.City))
                    throw new Exception("Please Check Data for City !");
                if (string.IsNullOrEmpty(r.PinCode))
                    throw new Exception("Please Check Data for Pincode !");

                string dupSql = @$"
                    SELECT COUNT(1)
                    FROM CUSTOMER
                    WHERE CUSTOMER_NAME LIKE '%{r.CustomerName}%'
                      AND BRANCH = '{r.BookingBranch}'";

                var dupCount = await _db.Database
                    .SqlQueryRaw<int>(dupSql)
                    .FirstAsync(ct);

                if (dupCount > 0)
                    throw new Exception("Customer Already Exists in This Branch !");

                string gstSql = @$"
                    SELECT COUNT(1)
                    FROM CUSTOMER
                    WHERE GSTIN = '{r.GstNumber}'
                      AND STATE <> '{r.State}'";

                var gstCount = await _db.Database
                    .SqlQueryRaw<int>(gstSql)
                    .FirstAsync(ct);

                if (gstCount > 0)
                    throw new Exception(
                        "Validation: GST Number Already Exists in Our System for Other State !");

                if (string.IsNullOrEmpty(r.ResponsibleBranches))
                    throw new Exception("Please Check Data For Responsible Branch !");

                if (string.IsNullOrEmpty(r.Modes))
                    throw new Exception("Please Check Data For Mode !");

                if (string.IsNullOrEmpty(r.DeliveryBranches))
                    throw new Exception("Please Check Data For Delivery Branch !");

                var corpCustCode = string.IsNullOrEmpty(r.CorpCustCode) ? "99999" : r.CorpCustCode;

                string requestNoSql = @$"
                    SELECT RIGHT('00000'+CAST(ISNULL(MAX(RIGHT(REQUEST_NO,5)),'0')+1 AS VARCHAR),5)
                    FROM CUSTOMER_CREATION_REQUEST
                    WHERE REQUEST_BRANCH='{r.RequestBranch}'";

                var seq = await _db.Database
                    .SqlQueryRaw<string>(requestNoSql)
                    .FirstAsync(ct);

                string reqNo = r.RequestBranch + seq;

                string insertSql = @$"
                INSERT INTO CUSTOMER_CREATION_REQUEST
                (
                 REQUEST_NO, REQUEST_DATE, REQUEST_BRANCH, CUSTOMER_NAME,
                 PAN_NUMBER, GSTIN, CUSTOMER_TYPE, CONTRACT_CUSTOMER,
                 RESPONSIBLE_BRANCH, MODE, CUSTOMER_ADDRESS,
                 STATE, CITY, PIN_CODE, CUSTOMER_EMAIL,
                 BOOKING_BRANCH, DELIVERY_BRANCH,
                 MIN_LOAD, PRODUCT, FREIGHT_BASIS, CREDIT_TERMS, REMARKS,
                 ENTRY_ON, ENTRY_BY, REQUEST_STATUS, CORP_CUST_CODE
                )
                VALUES
                (
                 '{reqNo}', GETDATE(), '{r.RequestBranch}', '{r.CustomerName}',
                 '{r.PanNumber}', '{r.GstNumber}', '{r.CustomerType}', '{r.ContractCustomer}',
                 '{r.ResponsibleBranches}', '{r.Modes}', '{r.Address}',
                 '{r.State}', '{r.City}', '{r.PinCode}', '{r.Email}',
                 '{r.BookingBranch}', '{r.DeliveryBranches}',
                 '{r.MinLoad}', '{r.Product}', '{r.FreightBasis}', '{r.CreditTerms}', '{r.Remarks}',
                 GETDATE(), '{r.UserCode}', 'A', '{corpCustCode}'
                )";

                await _db.Database.ExecuteSqlRawAsync(insertSql, ct);

                await tx.CommitAsync(ct);
                return true;
            } catch (Exception ex)
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}
