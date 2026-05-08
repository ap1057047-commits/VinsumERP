using ERP.Application.DTOs;

using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class GetBookingSlaConsigneeHandler : IRequestHandler<GetBookingSlaConsignee, List<DropdownItemDto>>
{
    private readonly ERPContext _context;

    public GetBookingSlaConsigneeHandler(ERPContext context)
    {
        _context = context;
    }

    public async Task<List<DropdownItemDto>> Handle(GetBookingSlaConsignee request, CancellationToken cancellationToken)
    {
        var sql = $@"
        SELECT 
            CAST(CUSTOMER_CODE AS VARCHAR) AS Value,
            UPPER(CUSTOMER_NAME) + ' : ' + CAST(CUSTOMER_CODE AS VARCHAR) AS Text
        FROM CUSTOMER
        WHERE BRANCH = '{request.DeliveryBranch}'
          AND CUSTOMER_NAME NOT LIKE '%VINSUM%'
        ORDER BY CUSTOMER_NAME";

        return await _context.Database
            .SqlQueryRaw<DropdownItemDto>(sql)
            .ToListAsync(cancellationToken);
    }
}
