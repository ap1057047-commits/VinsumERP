using ERP.Application.DTOs.BookingDetails;
using ERP.Application.Queries.BookingDetails;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ERP.Application.Handlers.BookingDetails
{
    public class GetBookingDetailsSummaryQueryHandler
        : IRequestHandler<GetBookingDetailsSummaryQuery, List<BookingDetailsSummaryDto>>
    {
        private readonly classTransConnection _db;

        public GetBookingDetailsSummaryQueryHandler(IConfiguration configuration)
        {
            _db = new classTransConnection(configuration);
        }

        public Task<List<BookingDetailsSummaryDto>> Handle(
            GetBookingDetailsSummaryQuery request,
            CancellationToken cancellationToken)
        {
            var result = new List<BookingDetailsSummaryDto>();

            string sql = @"
                SELECT  
                    BM.NEW_ZONE,
                    BM.BRANCH_CODE,
                    DD.PRODUCT_CODE,
                    COUNT(DD.DWBNO) AS TOTAL_DKT,
                    SUM(DD.ACTUALWEIGHT) AS TOTAL_WT 
                FROM DWB_DATA DD 
                JOIN Branch_Master BM 
                    ON BM.Branch_Code = DD.ORIGIN 
                WHERE DD.DWB_DATE BETWEEN GETDATE()-4 AND GETDATE()
                GROUP BY 
                    DD.PRODUCT_CODE,
                    BM.NEW_ZONE,
                    BM.BRANCH_CODE
                ORDER BY 
                    BM.NEW_ZONE
            ";

            DataSet ds = _db.getDataSet(sql);

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                result.Add(new BookingDetailsSummaryDto
                {
                    NewZone = row["NEW_ZONE"].ToString(),
                    BranchCode = row["BRANCH_CODE"].ToString(),
                    ProductCode = row["PRODUCT_CODE"].ToString(),
                    TotalDkt = int.Parse(row["TOTAL_DKT"].ToString()),
                    TotalWt = decimal.Parse(row["TOTAL_WT"].ToString())
                });
            }

            return Task.FromResult(result);
        }
    }
}
