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
    public class SearchBranchQueryHandler 
        : IRequestHandler<SearchBranchQuery, List<string>>
    {
        private readonly IConfiguration _configuration;

        public SearchBranchQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(
            SearchBranchQuery request,
            CancellationToken cancellationToken)
        {
            classTransConnection strConnection =
                new classTransConnection(_configuration);

            DataSet ds = strConnection.getDataSet(
                "select branch_name + '>' + branch_code as 'vendor' " +
                "from branch_master where IsActive='Y' and " +
                "(Branch_Code like '%" + request.prefixText + "%' or " +
                "branch_name like '%" + request.prefixText + "%')"
            );

            List<string> vendor = new List<string>();

            if (ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    vendor.Add(row["vendor"].ToString());
                }
            }

            return vendor;
        }
    }
}
