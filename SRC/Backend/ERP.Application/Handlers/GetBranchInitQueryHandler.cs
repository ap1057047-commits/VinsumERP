using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetBranchInitQueryHandler : IRequestHandler<GetBranchInitQuery, DocketEntryInitResponse>
{
    private readonly ERPContext _dbContext;

    public GetBranchInitQueryHandler(ERPContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DocketEntryInitResponse> Handle(GetBranchInitQuery request, CancellationToken cancellationToken)
    {
        var response = new DocketEntryInitResponse { IsSuccess = true };

        // 1a. Check Branch Type (BRANCH_MASTER)
        string branchTypeQuery = $@"SELECT BRANCH_TYPE FROM BRANCH_MASTER WHERE BRANCH_CODE='{request.BranchCode}'";

        var branchTypeResult = await _dbContext.Database
            .SqlQueryRaw<string>(branchTypeQuery)
            .ToListAsync(cancellationToken);

        if (branchTypeResult.Any() && branchTypeResult.First() == "H")
        {
            response.IsSuccess = false;
            response.Message = "Validation: Booking Not Allowed from HUB !";
            response.BookingAllowed = false;
            return response;
        }

        // 1b. Check CM_STAT_DTL for Online Docket enablement
        string statDtlQuery = $@"SELECT DWBID FROM CM_STAT_DTL WHERE BRANCH_CODE='{request.BranchCode}'";

        var statDtlCount = await _dbContext.Database
            .SqlQueryRaw<long>(statDtlQuery)
            .ToListAsync(cancellationToken);

        response.IsOnlineDocketAllowed = statDtlCount.Count > 0;

        string deliveryBranchSelect;
        if (request.BranchCode == "CCF")
        {
            deliveryBranchSelect = @"SELECT BRANCH_CODE AS Value, BRANCH_CODE +' > '+BRANCH_NAME AS Text FROM BRANCH_MASTER WHERE ISACTIVE='Y' AND BRANCH_TYPE='A' AND branch_code='JJR' ORDER BY 1";
        }
        else if (request.BranchCode == "SPNP")
        {
            deliveryBranchSelect = @"SELECT BRANCH_CODE AS Value, BRANCH_CODE +' > '+BRANCH_NAME AS Text FROM BRANCH_MASTER WHERE ISACTIVE='Y' AND branch_code IN ('SBNP','SCUP','SGGP','SPNP') ORDER BY 1";
        }
        else
        {
            deliveryBranchSelect = @"SELECT BRANCH_CODE AS Value, BRANCH_CODE +' > '+BRANCH_NAME AS Text FROM BRANCH_MASTER WHERE ISACTIVE='Y' AND BRANCH_CODE NOT IN ('DBR') AND BRANCH_TYPE='A' AND (BRANCH_CODE NOT LIKE 'V%' OR LEN(BRANCH_CODE)=3) ORDER BY 1";
        }

        var serviceModeTask = await _dbContext.Database
            .SqlQueryRaw<DropdownItemDto>(@"SELECT CODE AS Value, PRODUCT_NAME AS Text FROM SERVICE_MODE WHERE ISACTIVE='Y' ORDER BY PRODUCT_NAME;")
            .ToListAsync(cancellationToken);

        var paymentBasisTask = await _dbContext.Database
            .SqlQueryRaw<DropdownItemDto>(@"SELECT CODE AS Value, CODE+'--'+ DESCRIPTION AS Text FROM BOOKING_BASIS_MODE WHERE ISACTIVE='Y' ORDER BY DESCRIPTION;")
            .ToListAsync(cancellationToken);

        var packingTask = await _dbContext.Database
            .SqlQueryRaw<DropdownItemDto>(@"select Code AS Value, Description AS Text from Packing_Master where IsActive='Y' order by Description;")
            .ToListAsync(cancellationToken);

        var materialTask = await _dbContext.Database
            .SqlQueryRaw<DropdownItemDto>(@"select Code AS Value, Description AS Text from Material_Master where IsActive='Y' order by Description;")
            .ToListAsync(cancellationToken);

        var returnCustomerTask = await _dbContext.Database
            .SqlQueryRaw<DropdownItemDto>(@"SELECT DISTINCT CAST(A.CUSTOMER_CODE AS VARCHAR) AS Value, CAST(A.BRANCH AS VARCHAR)+' - '+CAST(A.CUSTOMER_CODE AS VARCHAR)+' - '+CAST(A.CUSTOMER_NAME AS VARCHAR) AS Text FROM CUSTOMER A 
                JOIN RPE_FLOW_MASTER B WITH(NOLOCK) ON (A.CUSTOMER_CODE=B.FROM_CUSTOMER)
                WHERE A.ISACTIVE='Y' AND LEN(ISNULL(A.GSTIN,''))>=15 ORDER BY 1;")
            .ToListAsync(cancellationToken);

        var deliveryBranchTask = await _dbContext.Database
            .SqlQueryRaw<DropdownItemDto>(deliveryBranchSelect)
            .ToListAsync(cancellationToken);


        //Map DTO results to final response format
        response.ServiceModes = serviceModeTask;
        response.PaymentBases = paymentBasisTask;
        response.PackingTypes = packingTask;
        response.MaterialTypes = materialTask;
        response.ReturnCustomers = returnCustomerTask;
        response.DeliveryBranches = deliveryBranchTask;

        response.Message = "Initialization and master data fetch successful.";
        return response;
    }
}