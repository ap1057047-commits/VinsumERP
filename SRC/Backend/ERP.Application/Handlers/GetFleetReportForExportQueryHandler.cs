using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Data;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetFleetReportForExportQueryHandler
    {
        private readonly ERPContext _context;

        public GetFleetReportForExportQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<DataTable>> Handle(GetFleetReportForExportQuery query)
        {
            try
            {
                // Validations
                if (query.FromDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<DataTable>
                    {
                        Success = false,
                        Message = "Validation: Enter From Date!"
                    };
                }

                if (query.ToDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<DataTable>
                    {
                        Success = false,
                        Message = "Validation: Enter To Date!"
                    };
                }

                var dataTable = new DataTable();

                var sql = @"
                    ;WITH CLN AS
                    (
                        SELECT REFNO, SUM(CASE WHEN ACK_IND='Y' THEN 1 ELSE 0 END) REC, COUNT(1) TOT 
                        FROM MNFHEADER 
                        GROUP BY REFNO
                    )
                    SELECT 
                        A.FLEET_NO,
                        A.ORIGIN,
                        A.DESTINATION,
                        CONVERT(VARCHAR, A.FLEET_DATE, 106) FLEET_DATE,
                        A.VEHICLE_NO,
                        A.DRIVER_NAME,
                        A.DRIVER_NO,
                        A.FLEET_WEIGHT,
                        A.STARTING_KM,
                        A.CLOSING_KM,
                        A.VIA1, A.VIA2, A.VIA3, A.VIA4, A.VIA5, A.VIA6, A.VIA7, A.VIA8, A.VIA9, A.VIA10,
                        A.FLEET_STATUS [OPERATION_CLOSE_STATUS],
                        CASE WHEN FINAL_CLOSE_STATUS = ISNULL('OPEN', NULL) THEN 'OPEN' ELSE 'CLOSE' END [FINAL_CLOSE_STATUS],
                        A.REMARK,
                        A.ADV_DIESEL_RATE,
                        A.ADV_DIESEL_QTY,
                        A.ADVANCE_DIESEL,
                        A.TOLL,
                        A.PARKING,
                        A.PERMIT,
                        A.RTO,
                        A.DRIVER_EXPENSE,
                        A.LOADING,
                        A.UNLOADING,
                        ISNULL(CLN.TOT, 0) [TOTAL CLN],
                        ISNULL(CLN.REC, 0) [TOTAL REC CLN],
                        A.MARKET_RATE,
                        A.LORRY_HIRE TOTAL_DIRE_COST
                    FROM FLEET_ENTRY A 
                    LEFT JOIN CLN ON (A.FLEET_NO = CLN.REFNO)
                    WHERE CAST(FLEET_DATE AS DATE) BETWEEN @FromDate AND @ToDate
                        AND ORIGIN = CASE WHEN @Origin = '' THEN ORIGIN ELSE @Origin END
                        AND DESTINATION = CASE WHEN @Destination = '' THEN DESTINATION ELSE @Destination END";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.CommandType = CommandType.Text;
                    command.Parameters.Add(new SqlParameter("@FromDate", query.FromDate.Date));
                    command.Parameters.Add(new SqlParameter("@ToDate", query.ToDate.Date));
                    command.Parameters.Add(new SqlParameter("@Origin", string.IsNullOrWhiteSpace(query.Origin) ? "" : query.Origin));
                    command.Parameters.Add(new SqlParameter("@Destination", string.IsNullOrWhiteSpace(query.Destination) ? "" : query.Destination));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        dataTable.Load(reader);
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<DataTable>
                {
                    Success = true,
                    Data = dataTable,
                    Message = "Data retrieved successfully for export."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<DataTable>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}