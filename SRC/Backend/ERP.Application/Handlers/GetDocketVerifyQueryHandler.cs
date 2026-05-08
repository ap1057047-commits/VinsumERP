using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;

public class GetDocketVerifyQueryHandler : IRequestHandler<GetDocketVerifyQuery, bool>
{
    private readonly ERPContext _dbContext;

    public GetDocketVerifyQueryHandler(ERPContext dbContext)
    {
        _dbContext = dbContext;
    }


    public async Task<bool> Handle(GetDocketVerifyQuery request, CancellationToken cancellationToken)
    {
        string sqlQuery = $@"
            SELECT COUNT(UID) AS DocketCount 
            FROM Stationary_Dtl 
            WHERE 
                IsActive='Y' 
                AND UsedDate IS NULL 
                AND Stationary_Type='Docket' 
                AND LrNumber='{request.DocketNumber}' 
                AND IssueTo='{request.BranchCode}'";

        var result = await _dbContext.Database
            .SqlQueryRaw<VerifyResultDto>(sqlQuery)
            .FirstOrDefaultAsync(cancellationToken);

        bool isValid = result?.DocketCount > 0;

        return isValid;
    }
}