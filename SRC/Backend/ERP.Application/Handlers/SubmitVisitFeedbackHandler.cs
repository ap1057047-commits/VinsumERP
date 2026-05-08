using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class SubmitVisitFeedbackHandler
    : IRequestHandler<SubmitVisitFeedbackCommand, string>
    {
        private readonly ERPContext _db;

        public SubmitVisitFeedbackHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<string> Handle(
            SubmitVisitFeedbackCommand request,
            CancellationToken ct)
        {
            if (request.Rows == null || request.Rows.Count == 0)
                return "Record Not Saved, Enter something!!";

            var conn = _db.Database.GetDbConnection();
            await conn.OpenAsync(ct);
            using var tx = conn.BeginTransaction();

            try
            {
                bool inserted = false;

                foreach (var row in request.Rows)
                {
                    if (string.IsNullOrWhiteSpace(row.CustBranch))
                        continue;

                    if (string.IsNullOrWhiteSpace(row.CustName))
                        return "Validation : Please Select Customer from List!";
                    if (string.IsNullOrWhiteSpace(row.Address))
                        return "Validation : Please Enter Customer Address!";
                    if (string.IsNullOrWhiteSpace(row.VisitDate))
                        return "Validation : Please Enter Visit Date";
                    if (string.IsNullOrWhiteSpace(row.Remarks))
                        return "Validation : Please Enter Detail & Remarks for Visit!";
                    if (string.IsNullOrWhiteSpace(request.VisitedBy))
                        return "Validation : Please Check Data for Visited By !";

                    string customerCode =
                        row.CustName.Split('>')[0].Trim();

                    string visitedBy =
                        request.VisitedBy.Split('>')[0].Trim();

                    string sql = @$"
                    INSERT INTO CUST_VISIT_FEEDBACK_ENTRY
                    (
                        BRANCH,
                        CUSTOMER_CODE,
                        ADDRESS,
                        VISIT_DATE,
                        MOBILE_NO,
                        VISIT_REMARK,
                        CREATED_BY,
                        CREATED_ON,
                        VISITED_BY
                    )
                    VALUES
                    (
                        '{row.CustBranch}',
                        '{customerCode}',
                        '{row.Address}',
                        '{row.VisitDate}',
                        '{row.MobileNo}',
                        '{row.Remarks}',
                        '{request.UserCode}',
                        GETDATE(),
                        '{visitedBy}'
                    )";

                    using var cmd = conn.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = sql;

                    await cmd.ExecuteNonQueryAsync(ct);

                    inserted = true;
                }

                tx.Commit();

                return inserted
                    ? "Saved Successfully !!"
                    : "Record Not Saved, Enter something!!";
            }
            catch (Exception ex)
            {
                tx.Rollback();
                return "Error: " + ex.Message;
            }
        }
    }
}
