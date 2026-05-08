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
    public class GetDestinationBranchesByZoneQueryHandler
        : IRequestHandler<GetDestinationBranchesByZoneQuery, List<string>>
    {
        private readonly IConfiguration _configuration;

        public GetDestinationBranchesByZoneQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(
            GetDestinationBranchesByZoneQuery request,
            CancellationToken cancellationToken)
        {
            string sql =
                @"SELECT DISTINCT branch_code VAL 
                  FROM BRANCH_MASTER 
                  WHERE NEW_ZONE='" + request.DestinationZone + @"'
                  AND ISACTIVE='Y' 
                  AND BRANCH_CODE NOT LIKE ('%T') 
                  ORDER BY 1";

            classTransConnection oper =
                new classTransConnection(_configuration);

            DataSet ds = oper.getDataSet(sql);

            List<string> branches = new List<string>();

            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    branches.Add(row["VAL"].ToString());
                }
            }

            return branches;
        }
    }
}
