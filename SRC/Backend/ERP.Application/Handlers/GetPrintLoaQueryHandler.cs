using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetPrintLoaQueryHandler : IRequestHandler<GetPrintLoaQuery, PrintLoaDto>
    {
        private readonly ERPContext _context;

        public GetPrintLoaQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<PrintLoaDto> Handle(GetPrintLoaQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.LoaNumber))
            {
                throw new ArgumentException("LOA number is required");
            }

            var loaData = new PrintLoaDto();
            var sql = $@"
                SELECT TOP 1
                    A.FLEET_NO AS LoaNumber,
                    FORMAT(A.FLEET_DATE, 'dd-MMM-yyyy') AS LoaDate,
                    A.VEHICLE_NO AS VehicleNo,
                    A.DRIVER_NAME AS DriverName,
                    A.ORIGIN AS Origin,
                    A.DESTINATION AS Destination,
                    FORMAT(A.FLEET_DATE, 'dd-MMM-yyyy') AS ValidFrom,
                    FORMAT(DATEADD(DAY, 30, A.FLEET_DATE), 'dd-MMM-yyyy') AS ValidTo,
                    'OPERATIONS MANAGER' AS AuthorizedBy
                FROM FLEET_ENTRY A WITH(NOLOCK)
                WHERE A.FLEET_NO = '{request.LoaNumber}'";

            var connection = _context.Database.GetDbConnection();
            var wasConnectionClosed = connection.State == System.Data.ConnectionState.Closed;
            
            if (wasConnectionClosed)
            {
                await connection.OpenAsync(cancellationToken);
            }

            try
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    using (var reader = await command.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            loaData.LoaNumber = reader["LoaNumber"]?.ToString() ?? "";
                            loaData.LoaDate = reader["LoaDate"]?.ToString() ?? "";
                            loaData.VehicleNo = reader["VehicleNo"]?.ToString() ?? "";
                            loaData.DriverName = reader["DriverName"]?.ToString() ?? "";
                            loaData.Origin = reader["Origin"]?.ToString() ?? "";
                            loaData.Destination = reader["Destination"]?.ToString() ?? "";
                            loaData.ValidFrom = reader["ValidFrom"]?.ToString() ?? "";
                            loaData.ValidTo = reader["ValidTo"]?.ToString() ?? "";
                            loaData.AuthorizedBy = reader["AuthorizedBy"]?.ToString() ?? "";
                        }
                        else
                        {
                            throw new ArgumentException($"LOA number {request.LoaNumber} not found");
                        }
                    }
                }

                return loaData;
            }
            finally
            {
                if (wasConnectionClosed && connection.State == System.Data.ConnectionState.Open)
                {
                    await connection.CloseAsync();
                }
            }
        }
    }
}

