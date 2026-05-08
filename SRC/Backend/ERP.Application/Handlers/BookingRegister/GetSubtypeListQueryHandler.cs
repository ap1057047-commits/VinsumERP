using MediatR;
using Microsoft.Extensions.Configuration;
using ERP.Infrastructure.Data;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using ERP.Application.Queries.BookingRegister;

namespace ERP.Application.Handlers.BookingRegister
{
    public class GetSubtypeListQueryHandler 
        : IRequestHandler<GetSubtypeListQuery, List<string>>
    {
        private readonly IConfiguration _configuration;

        public GetSubtypeListQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(
            GetSubtypeListQuery request,
            CancellationToken cancellationToken)
        {
            string command = "select 'value' as value";

            if (request.selectionText == "Mode")
            {
                command = "select distinct  code as value  from Service_Mode order by code";
            }
            else if (request.selectionText == "Basis")
            {
                command = "SELECT DISTINCT PAYMENT_TYPE as value FROM DWB_DATA WHERE PAYMENT_TYPE IN ('BOD','COD','FOC','FOD','PAID','TBB')";
            }

            classTransConnection strConnection =
                new classTransConnection(_configuration);

            DataSet ds = strConnection.getDataSet(command);

            List<string> list = new List<string>();

            list.Add("ALL");

            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    list.Add(row["value"].ToString());
                }
            }

            return list;
        }
    }
}
