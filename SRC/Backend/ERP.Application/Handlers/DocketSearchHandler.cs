using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class DocketSearchHandler : IRequestHandler<DocketSearchQuery, List<DocketNoDetails>>
    {

        private readonly ERPContext _dbContext;

        public DocketSearchHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<List<DocketNoDetails>> Handle(
           DocketSearchQuery request,
           CancellationToken cancellationToken)
        {
              string sql = string.Format("SELECT bookletNo, From_Location FromLocation, To_Location ToLocation, Dispatch_Date DispatchDate," +
                "From_Series FromSeries, To_Series ToSeries, (To_Series - From_Series + 1) AS Quantity, (SELECT COUNT(*) FROM Stationary_Dtl" +
                " WHERE LRNUMBER BETWEEN From_Series AND To_Series AND IsActive='N') AS Used, STATUS, Received_Branch ReceivedBranch, StationaryType " +
                " FROM Stationery_Allocation WHERE {0} BETWEEN From_Series AND To_Series ", request.DocketNo);

 

            return await _dbContext.Database
                .SqlQueryRaw<DocketNoDetails>(sql, request.DocketNo)
                .ToListAsync(cancellationToken);



        }
    }
}
