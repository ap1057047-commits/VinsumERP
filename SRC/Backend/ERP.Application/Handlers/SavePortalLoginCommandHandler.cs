using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace ERP.Application.Handlers
{
    public class SavePortalLoginCommandHandler : IRequestHandler<SavePortalLoginCommand, string>
    {
        private readonly ERPContext _dbContext;

        public SavePortalLoginCommandHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<string> Handle(SavePortalLoginCommand request, CancellationToken ct)
        {
            using var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(ct);
            using var tx = conn.BeginTransaction();

            try
            {
                var data = request.Data;

                if (data.Type == "N")
                {
                    string insertSql = $@"
                    INSERT INTO cust_portal_login(CORP_CUST_CODE, login_id, pwd, created_date, created_by, valid)
                    SELECT '{data.CorpCustCode}', '{data.LoginId}', '{data.Password}', GETDATE(),
                           '{data.CreatedBy}', '{data.Valid}'
                    WHERE NOT EXISTS (
                        SELECT 'X' FROM cust_portal_login WHERE CORP_CUST_CODE='{data.CorpCustCode}'
                    )";

                    await Execute(conn, tx, insertSql);
                }
                else
                {
                    string updateSql = $@"
                    UPDATE cust_portal_login 
                    SET valid='{data.Valid}'
                    WHERE login_id='{data.LoginId}'";

                    await Execute(conn, tx, updateSql);
                }

                string updateName = @"
                UPDATE C SET C.CUST_NAME=(SELECT TOP 1 CC.LEAGLE_NAME 
                                           FROM CORP_CUSTOMER_MAST CC 
                                           WHERE CC.corp_cust_code=C.CORP_CUST_CODE AND CC.LEAGLE_NAME IS NOT NULL)
                FROM cust_portal_login C 
                WHERE ISNULL(C.cust_name,'')<>''";

                await Execute(conn, tx, updateName);

                string deleteMenu = $@"DELETE FROM CUST_PORTAL_MENU WHERE login_id='{data.LoginId}'";
                await Execute(conn, tx, deleteMenu);

                foreach (var m in data.Menu.Where(x => x.STATUS != ""))
                {
                    string insertMenu = $@"
                    INSERT INTO CUST_PORTAL_MENU(SRNO, login_id, form_url, menu_status, create_on, created_by, menu_display_name)
                    VALUES ('{m.SRNO}','{data.LoginId}','{m.FORM_URL}','{m.STATUS}',GETDATE(),'{data.CreatedBy}','{m.MENU_DISPLAY_NAME}')";

                    await Execute(conn, tx, insertMenu);
                }

                tx.Commit();
                return "Submitted Successfully!";
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private async Task Execute(DbConnection conn, DbTransaction tx, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = sql;
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
