using ERP.Application.Queries;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ERP.Infrastructure.Data;
using ERP.Application.DTOs;

namespace ERP.Application.Handlers
{
    public class GetServiceTypeQueryHandler : IRequestHandler<GetServiceTypeQuery, List<DropdownItemDto>>
    {
        private readonly ERPContext _dbContext;

        public GetServiceTypeQueryHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<DropdownItemDto>> Handle(GetServiceTypeQuery request, CancellationToken cancellationToken)
        {
            string sqlQuery = $@"
            SELECT SERVICETYPE AS Value, SERVICETYPE AS Text 
            FROM EXPRESSPRODUCTDETAILS 
            WHERE PRODUCT = '{request.ProductCode}'";

            // Execute the raw query.
            var serviceTypes = await _dbContext.Database
                .SqlQueryRaw<DropdownItemDto>(sqlQuery)
                .ToListAsync(cancellationToken);

            return serviceTypes;
        }
    }
}
