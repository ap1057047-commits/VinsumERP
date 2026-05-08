using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetFleetReportQueryHandler
    {
        private readonly ERPContext _context;

        public GetFleetReportQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<FleetReportDto>>> Handle(GetFleetReportQuery query)
        {
            try
            {
                // Validations
                if (query.FromDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<List<FleetReportDto>>
                    {
                        Success = false,
                        Message = "Validation: Enter From Date!"
                    };
                }

                if (query.ToDate == DateTime.MinValue)
                {
                    return new ApiResponseDto<List<FleetReportDto>>
                    {
                        Success = false,
                        Message = "Validation: Enter To Date!"
                    };
                }

                var fleetReports = new List<FleetReportDto>();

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
                        ISNULL(CLN.TOT, 0) [TOTAL_CLN],
                        ISNULL(CLN.REC, 0) [TOTAL_REC_CLN],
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
                    command.Parameters.Add(new SqlParameter("@FromDate", query.FromDate.Date));
                    command.Parameters.Add(new SqlParameter("@ToDate", query.ToDate.Date));
                    command.Parameters.Add(new SqlParameter("@Origin", string.IsNullOrWhiteSpace(query.Origin) ? "" : query.Origin));
                    command.Parameters.Add(new SqlParameter("@Destination", string.IsNullOrWhiteSpace(query.Destination) ? "" : query.Destination));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            fleetReports.Add(new FleetReportDto
                            {
                                FleetNo = reader["FLEET_NO"]?.ToString(),
                                Origin = reader["ORIGIN"]?.ToString(),
                                Destination = reader["DESTINATION"]?.ToString(),
                                FleetDate = reader["FLEET_DATE"]?.ToString(),
                                VehicleNo = reader["VEHICLE_NO"]?.ToString(),
                                DriverName = reader["DRIVER_NAME"]?.ToString(),
                                DriverNo = reader["DRIVER_NO"]?.ToString(),
                                FleetWeight = reader["FLEET_WEIGHT"] != DBNull.Value ? Convert.ToDecimal(reader["FLEET_WEIGHT"]) : 0,
                                StartingKm = reader["STARTING_KM"] != DBNull.Value ? Convert.ToDecimal(reader["STARTING_KM"]) : 0,
                                ClosingKm = reader["CLOSING_KM"] != DBNull.Value ? Convert.ToDecimal(reader["CLOSING_KM"]) : 0,
                                Via1 = reader["VIA1"]?.ToString(),
                                Via2 = reader["VIA2"]?.ToString(),
                                Via3 = reader["VIA3"]?.ToString(),
                                Via4 = reader["VIA4"]?.ToString(),
                                Via5 = reader["VIA5"]?.ToString(),
                                Via6 = reader["VIA6"]?.ToString(),
                                Via7 = reader["VIA7"]?.ToString(),
                                Via8 = reader["VIA8"]?.ToString(),
                                Via9 = reader["VIA9"]?.ToString(),
                                Via10 = reader["VIA10"]?.ToString(),
                                OperationCloseStatus = reader["OPERATION_CLOSE_STATUS"]?.ToString(),
                                FinalCloseStatus = reader["FINAL_CLOSE_STATUS"]?.ToString(),
                                Remark = reader["REMARK"]?.ToString(),
                                AdvDieselRate = reader["ADV_DIESEL_RATE"] != DBNull.Value ? Convert.ToDecimal(reader["ADV_DIESEL_RATE"]) : 0,
                                AdvDieselQty = reader["ADV_DIESEL_QTY"] != DBNull.Value ? Convert.ToDecimal(reader["ADV_DIESEL_QTY"]) : 0,
                                AdvanceDiesel = reader["ADVANCE_DIESEL"] != DBNull.Value ? Convert.ToDecimal(reader["ADVANCE_DIESEL"]) : 0,
                                Toll = reader["TOLL"] != DBNull.Value ? Convert.ToDecimal(reader["TOLL"]) : 0,
                                Parking = reader["PARKING"] != DBNull.Value ? Convert.ToDecimal(reader["PARKING"]) : 0,
                                Permit = reader["PERMIT"] != DBNull.Value ? Convert.ToDecimal(reader["PERMIT"]) : 0,
                                Rto = reader["RTO"] != DBNull.Value ? Convert.ToDecimal(reader["RTO"]) : 0,
                                DriverExpense = reader["DRIVER_EXPENSE"] != DBNull.Value ? Convert.ToDecimal(reader["DRIVER_EXPENSE"]) : 0,
                                Loading = reader["LOADING"] != DBNull.Value ? Convert.ToDecimal(reader["LOADING"]) : 0,
                                Unloading = reader["UNLOADING"] != DBNull.Value ? Convert.ToDecimal(reader["UNLOADING"]) : 0,
                                TotalCln = reader["TOTAL_CLN"] != DBNull.Value ? Convert.ToInt32(reader["TOTAL_CLN"]) : 0,
                                TotalRecCln = reader["TOTAL_REC_CLN"] != DBNull.Value ? Convert.ToInt32(reader["TOTAL_REC_CLN"]) : 0,
                                MarketRate = reader["MARKET_RATE"] != DBNull.Value ? Convert.ToDecimal(reader["MARKET_RATE"]) : 0,
                                TotalDireCost = reader["TOTAL_DIRE_COST"] != DBNull.Value ? Convert.ToDecimal(reader["TOTAL_DIRE_COST"]) : 0
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<FleetReportDto>>
                {
                    Success = true,
                    Data = fleetReports,
                    Message = fleetReports.Count > 0 
                        ? "Fleet report retrieved successfully." 
                        : "No data found!"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<FleetReportDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}