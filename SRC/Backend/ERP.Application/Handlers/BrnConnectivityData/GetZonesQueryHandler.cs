using MediatR;
using Microsoft.Extensions.Configuration;
using ERP.Infrastructure.Data;
using ERP.Application.Queries.BrnConnectivityData;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers.BrnConnectivityData
{
    public class GetZonesQueryHandler
        : IRequestHandler<GetZonesQuery, List<string>>
    {
        private readonly IConfiguration _configuration;

        public GetZonesQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(
            GetZonesQuery request,
            CancellationToken cancellationToken)
        {
            string sql = "";

            if (request.BranchType == "CRPRT")
            {
                sql = @"SELECT DISTINCT NEW_ZONE VAL 
                        FROM BRANCH_MASTER 
                        WHERE NEW_ZONE IS NOT NULL 
                        AND ISACTIVE='Y' 
                        ORDER BY 1";
            }
            else
            {
                sql = @"SELECT DISTINCT NEW_ZONE VAL 
                        FROM BRANCH_MASTER 
                        WHERE NEW_ZONE IS NOT NULL 
                        AND ISACTIVE='Y' 
                        AND BRANCH_CODE='" + request.Branch + @"' 
                        ORDER BY 1";
            }

            classTransConnection oper =
                new classTransConnection(_configuration);

            DataSet ds = oper.getDataSet(sql);

            List<string> zones = new List<string>();

            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    zones.Add(row["VAL"].ToString());
                }
            }

            return zones;
        }
    }
}
