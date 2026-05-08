using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Handlers
{
    public class GetCustomerBookingReviewHandler : IRequestHandler<GetCustomerBookingReviewQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _dbContext;

        public GetCustomerBookingReviewHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetCustomerBookingReviewQuery request, CancellationToken cancellationToken)
        {
            string sqlCommand = "EXEC CustomerBookingReview @EffectiveDate, @FromDate, @ToDate";

            var parameters = new[]
            {
                new SqlParameter("@EffectiveDate", request.EffectiveDate),
                new SqlParameter("@FromDate", request.FromDate),
                new SqlParameter("@ToDate", request.ToDate)
            };

            var dataTable = new DataTable();
            await using (var connection = _dbContext.Database.GetDbConnection())
            {
                await connection.OpenAsync(cancellationToken);
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = sqlCommand;
                    command.Parameters.AddRange(parameters);
                    command.CommandType = CommandType.Text;

                    await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                    {
                        dataTable.Load(reader);
                    }
                }
            }

            var results = new List<Dictionary<string, object>>();
            foreach (DataRow row in dataTable.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dataTable.Columns)
                {
                    string key = col.ColumnName.Replace("[", "").Replace("]", "").Replace(" ", "");
                    dict.Add(key, row[col.ColumnName]);
                }
                results.Add(dict);
            }

            return results;
        }
    }
}
