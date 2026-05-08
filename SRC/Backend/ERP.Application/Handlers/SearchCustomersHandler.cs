using ERP.Application.Queries;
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
    public class SearchCustomersHandler
    : IRequestHandler<SearchCustomersQuery, List<string>>
    {
        private readonly ERPContext _dbContext;

        public SearchCustomersHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<string>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken)
        {
            string sql = "";
            var list = new List<string>();

            var contextKey = request.BranchTypeAndBranch ?? "";
            string prefix = request.Prefix ?? "";

            if (!string.IsNullOrWhiteSpace(contextKey))
            {
                string[] parts = contextKey.Split('>');
                string branch = parts[0].Trim();
                string custType = parts.Length > 1 ? parts[1].Trim() : "";

                if (custType.Contains("CORP"))
                {
                    sql = @$"
                    SELECT DISTINCT A.Corp_cust_name + '>' + CAST(A.corp_cust_code AS VARCHAR) AS vendor
                    FROM CORP_CUSTOMER_MAST A
                    WHERE (A.customer_code LIKE '%{prefix}%'
                        OR A.customer_name LIKE '%{prefix}%'
                        OR A.corp_cust_code LIKE '%{prefix}%'
                        OR A.Corp_cust_name LIKE '%{prefix}%')
                        {(branch != "" ? $"AND A.branch='{branch}'" : "")}
                ";
                }
                else
                {
                    sql = @$"
                    SELECT DISTINCT A.customer_name + '>' + CONVERT(VARCHAR, A.CUSTOMER_CODE) AS vendor
                    FROM Customer A
                    WHERE A.IsActive='Y'
                        AND (A.customer_name LIKE '%{prefix}%'
                        OR A.customer_code LIKE '%{prefix}%')
                        {(branch != "" ? $"AND A.branch='{branch}'" : "")}
                ";
                }
            }

            var conn = _dbContext.Database.GetDbConnection();
            await conn.OpenAsync(cancellationToken);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                list.Add(reader.GetString(0));
            }

            return list;
        }
    }
}
