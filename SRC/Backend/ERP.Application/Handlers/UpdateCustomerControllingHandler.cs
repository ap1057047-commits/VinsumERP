using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Handlers
{
    public class UpdateCustomerControllingHandler : IRequestHandler<UpdateCustomerControllingCommand, bool>
    {
        private readonly ERPContext _dbContext;

        public UpdateCustomerControllingHandler(ERPContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(UpdateCustomerControllingCommand request, CancellationToken cancellationToken)
        {
            if (request.Items == null || request.Items.Count == 0)
                return false;

            await using var tx = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                const string sql = @"
                UPDATE CUSTOMER 
                SET CONTROLLING_BRANCH = {0}
                WHERE CUSTOMER_CODE = {1}";

                foreach (var item in request.Items)
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(
                        sql,
                        item.CONTROLLING_BRANCH,
                        item.CUSTOMER_CODE
                    );
                }

                await tx.CommitAsync();
                return true;
            } catch (Exception ex)
            {
                await tx.RollbackAsync();
                throw;
            }
        }
    }
}
