using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class UpdateKamHandler
    : IRequestHandler<UpdateKamCommand, string>
    {
        private readonly ERPContext _db;

        public UpdateKamHandler(ERPContext db)
        {
            _db = db;
        }

        public async Task<string> Handle(UpdateKamCommand req, CancellationToken ct)
        {
            try
            {
                decimal.TryParse(req.MonthlyContractedValue, out var contracted);
                decimal.TryParse(req.MonthlyPotentialvalue, out var potential);

                string kam = Strip(req.KamEmplid);
                string sale = Strip(req.SalesPersonEmplid);
                string mgr = Strip(req.ManagerEmplid);
                string cust = Strip(req.CustomerCode);

                var conn = _db.Database.GetDbConnection();
                await conn.OpenAsync(ct);

                using var tx = conn.BeginTransaction();

                try
                {
                    string historySql =
                        @"INSERT INTO CUSTOMER_HISTORY 
                      SELECT * FROM CUSTOMER WHERE CUSTOMER_CODE = @cust";

                    using (var hcmd = conn.CreateCommand())
                    {
                        hcmd.Transaction = tx;
                        hcmd.CommandText = historySql;
                        hcmd.Parameters.Add(
                            new SqlParameter("@cust", cust));
                        await hcmd.ExecuteNonQueryAsync(ct);
                    }

                    string updateSql = @"
                    UPDATE CUSTOMER SET 
                         KAM_EMPLID=@kam,
                         SALES_PERSON_EMPLID=@sale,
                         MANAGER_EMPLID=@mgr,
                         MONTHLY_CONTRACTED_VALUE=@con,
                         MONTHLY_POTENTIAL_VALUE=@pot
                    WHERE CUSTOMER_CODE=@cust";

                    using (var ucmd = conn.CreateCommand())
                    {
                        ucmd.Transaction = tx;
                        ucmd.CommandText = updateSql;

                        ucmd.Parameters.Add(new SqlParameter("@kam", kam));
                        ucmd.Parameters.Add(new SqlParameter("@sale", sale));
                        ucmd.Parameters.Add(new SqlParameter("@mgr", mgr));
                        ucmd.Parameters.Add(new SqlParameter("@con", contracted));
                        ucmd.Parameters.Add(new SqlParameter("@pot", potential));
                        ucmd.Parameters.Add(new SqlParameter("@cust", cust));

                        await ucmd.ExecuteNonQueryAsync(ct);
                    }

                    tx.Commit();
                    return "Success";
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    return "Error during transaction: " + ex.Message;
                }
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        private string Strip(string input)
            => string.IsNullOrEmpty(input)
                ? "" :
               (input.Contains("-")
                   ? input.Split('-')[1].Trim()
                   : input);
    }
}
