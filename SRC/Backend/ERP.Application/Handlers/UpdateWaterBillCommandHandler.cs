using ERP.Application.Commands;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers;

public class UpdateWaterBillCommandHandler : IRequestHandler<UpdateWaterBillCommand, CommandResult>
{
    private readonly ERPContext _context;
    private readonly IConfiguration _configuration;
    private readonly CommandExecutor _commandExecutor;

    public UpdateWaterBillCommandHandler(ERPContext context, IConfiguration configuration, CommandExecutor commandExecutor)
    {
        _context = context;
        _configuration = configuration;
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        _commandExecutor = new CommandExecutor(connectionString!);
    }

    public async Task<CommandResult> Handle(UpdateWaterBillCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var parameters = new[]
            {
                    new SqlParameter("@ID", SqlDbType.VarChar) { Value = request.Id.ToString() },
                    new SqlParameter("@Payment_Date", SqlDbType.Date) { Value = request.PaymentDate ?? (object)DBNull.Value },
                    new SqlParameter("@UTR_Details", SqlDbType.VarChar) { Value = request.UTRDetails ?? (object)DBNull.Value }
                };

            await _commandExecutor.ExecuteNonQueryAsync("uspAdminModuleWaterUpdateData", parameters, cancellationToken);

            return new CommandResult
            {
                IsSuccess = true,
                Message = "Updated successfully"
            };
        }
        catch (Exception ex)
        {
            return new CommandResult
            {
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }
}
