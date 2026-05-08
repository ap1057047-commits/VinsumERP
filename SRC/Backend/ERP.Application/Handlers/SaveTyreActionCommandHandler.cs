using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class SaveTyreActionCommandHandler : IRequestHandler<SaveTyreActionCommand, TyreActionResponseDto>
    {
        private readonly ERPContext _context;

        public SaveTyreActionCommandHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<TyreActionResponseDto> Handle(SaveTyreActionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Validations
                if (string.IsNullOrWhiteSpace(request.VehicleNo))
                {
                    throw new ArgumentException("Vehicle number is required");
                }

                if (string.IsNullOrWhiteSpace(request.TyreNo))
                {
                    throw new ArgumentException("Tyre number is required");
                }

                if (request.Action != "ATTACH" && request.Action != "DETACH")
                {
                    throw new ArgumentException("Action must be either ATTACH or DETACH");
                }

                if (request.ActionDate == DateTime.MinValue)
                {
                    throw new ArgumentException("Action date is required");
                }

                // Insert tyre action record into TyreAttachRemove table
                // For ATTACH: set AttachDate, for DETACH: set RemoveDate
                var sql = request.Action == "ATTACH" 
                    ? @"INSERT INTO TyreAttachRemove 
                        (VehicleNo, TyreSerialNumber, TyrePosition, AttachDate, StartingKm, Remarks, CreatedBy, CreatedDate)
                        VALUES 
                        (@VehicleNo, @TyreNo, @Position, @ActionDate, @CurrentKm, @Remarks, @EntryBy, GETDATE())"
                    : @"UPDATE TyreAttachRemove 
                        SET RemoveDate = @ActionDate, EndKm = @CurrentKm, Remarks = @Remarks, ModifiedBy = @EntryBy, ModifiedDate = GETDATE()
                        WHERE VehicleNo = @VehicleNo AND TyreSerialNumber = @TyreNo AND RemoveDate IS NULL";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.Add(new SqlParameter("@VehicleNo", request.VehicleNo));
                    command.Parameters.Add(new SqlParameter("@TyreNo", request.TyreNo));
                    command.Parameters.Add(new SqlParameter("@Action", request.Action));
                    command.Parameters.Add(new SqlParameter("@ActionDate", request.ActionDate));
                    command.Parameters.Add(new SqlParameter("@Position", (object?)request.Position ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@CurrentKm", (object?)request.CurrentKm ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@Remarks", (object?)request.Remarks ?? DBNull.Value));
                    command.Parameters.Add(new SqlParameter("@EntryBy", (object?)request.EntryBy ?? DBNull.Value));

                    await _context.Database.OpenConnectionAsync(cancellationToken);
                    var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
                    await _context.Database.CloseConnectionAsync();

                    if (rowsAffected > 0)
                    {
                        return new TyreActionResponseDto
                        {
                            Success = true,
                            Message = $"Tyre {request.Action.ToLower()}ed successfully",
                            TyreNo = request.TyreNo
                        };
                    }
                    else
                    {
                        throw new Exception("Failed to save tyre action");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                return new TyreActionResponseDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving tyre action: {ex.Message}", ex);
            }
        }
    }
}

