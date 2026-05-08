using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class GetCustomerLoginDetailQueryHandler : IRequestHandler<GetCustomerLoginDetailQuery, CustomerLoginDetailResponse>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerLoginDetailQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CustomerLoginDetailResponse> Handle(GetCustomerLoginDetailQuery request, CancellationToken ct)
        {
            var response = new CustomerLoginDetailResponse();

            if (request.Type == "O")
            {
                string loginSql = $@"
                SELECT login_id, pwd, valid 
                FROM CUST_PORTAL_LOGIN 
                WHERE CORP_CUST_CODE='{request.CorpCustCode}'";

                var login = await _dbContext.Database.SqlQueryRaw<CustomerLoginDetailDto>(loginSql).FirstOrDefaultAsync(ct);

                if (login != null)
                {
                    response.LoginId = login.login_id;
                    response.Password = login.pwd;
                    response.Valid = login.valid;
                }

                string menuSql = $@"
                    SELECT DISTINCT 
                        CAST(A.SRNO AS VARCHAR(10)) AS SRNO,
                        A.FORM_URL,
                        A.MENU_DISPLAY_NAME,
                        A.MENU_STATUS AS STATUS
                    FROM CUST_PORTAL_MENU A 
                    JOIN CUST_PORTAL_LOGIN B 
                         ON A.LOGIN_ID=B.login_id AND B.CORP_CUST_CODE='{request.CorpCustCode}'

                    UNION

                    SELECT DISTINCT 
                        CAST(AA.SRNO AS VARCHAR(10)) AS SRNO,
                        AA.FORM_URL,
                        AA.MENU_DISPLAY_NAME,
                        'DISABLE' AS STATUS
                    FROM CUST_PORTAL_MENU AA
                    WHERE AA.form_url NOT IN (
                        SELECT DISTINCT FORM_URL 
                        FROM CUST_PORTAL_MENU 
                        WHERE LOGIN_ID='{response.LoginId}'
                    )
                    ORDER BY 1";

                response.Menu = await _dbContext.Database.SqlQueryRaw<CustMenuItemDto>(menuSql).ToListAsync(ct);
            }
            else
            {
                string newMenuSql = @"
                    SELECT DISTINCT 
                        CAST(SRNO AS VARCHAR(10)) AS SRNO,
                        FORM_URL,
                        MENU_DISPLAY_NAME,
                        'DISABLE' AS STATUS
                    FROM CUST_PORTAL_MENU 
                    ORDER BY SRNO";

                response.Menu = await _dbContext.Database.SqlQueryRaw<CustMenuItemDto>(newMenuSql).ToListAsync(ct);
            }

            return response;
        }
    }
}
