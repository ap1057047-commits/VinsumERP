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
    public class SearchCustomersQueryHandler
        : IRequestHandler<BookingRegisterSearchCustomersQuery, List<string>>
    {
        private readonly IConfiguration _configuration;

        public SearchCustomersQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<List<string>> Handle(
            BookingRegisterSearchCustomersQuery request,
            CancellationToken cancellationToken)
        {
            classTransConnection strConnection =
                new classTransConnection(_configuration);

            DataSet ds = strConnection.getDataSet(
                "select customer_name + '>' + convert(varchar,CUSTOMER_CODE) as 'vendor' " +
                "from Customer where IsActive='Y' and customer_name like '%" + request.prefixText + "%'"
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
