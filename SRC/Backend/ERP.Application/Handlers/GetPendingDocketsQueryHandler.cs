using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;

namespace ERP.Application.Handlers
{
    public class GetPendingDocketsQueryHandler
    {
        private readonly ERPContext _context;

        public GetPendingDocketsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<List<PendingDocketDto>>> Handle(GetPendingDocketsQuery query)
        {
            try
            {
                var dockets = new List<PendingDocketDto>();

                var sql = @"
                    SELECT 
                        dwbno as DocketNo, 
                        CONVERT(varchar, dwb_date, 106) as Date, 
                        Origin, 
                        Destination, 
                        PRODUCT_CODE as Mode, 
                        PAYMENT_TYPE as Basis, 
                        (SELECT customer_name FROM Customer WHERE CUSTOMER_CODE = BILL_CUSTOMER_CODE) as BillingCustomer, 
                        (SELECT customer_name FROM Customer WHERE CUSTOMER_CODE = SHIPPER_CODE) as BookingCustomer, 
                        (SELECT customer_name FROM Customer WHERE CUSTOMER_CODE = CONSIGNEE_CODE) as DeliveryCustomer, 
                        TOTAL_PCS as Pieces, 
                        ACTUALWEIGHT as ActualWeight, 
                        CHARGABLE_WEIGHT as ChargeableWeight 
                    FROM dwb_data 
                    WHERE origin = @BranchCode 
                        AND dwb_date >= '01JUL2017' 
                        AND PAYMENT_TYPE IN ('PAID', 'FOD') 
                        AND ISNULL(TOTAL_CHARGE, 0) = 0";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.Add(new SqlParameter("@BranchCode", query.BranchCode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            dockets.Add(new PendingDocketDto
                            {
                                DocketNo = reader["DocketNo"]?.ToString(),
                                Date = reader["Date"]?.ToString(),
                                Origin = reader["Origin"]?.ToString(),
                                Destination = reader["Destination"]?.ToString(),
                                Mode = reader["Mode"]?.ToString(),
                                Basis = reader["Basis"]?.ToString(),
                                BillingCustomer = reader["BillingCustomer"]?.ToString(),
                                BookingCustomer = reader["BookingCustomer"]?.ToString(),
                                DeliveryCustomer = reader["DeliveryCustomer"]?.ToString(),
                                Pieces = reader["Pieces"]?.ToString(),
                                ActualWeight = reader["ActualWeight"]?.ToString(),
                                ChargeableWeight = reader["ChargeableWeight"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                return new ApiResponseDto<List<PendingDocketDto>>
                {
                    Success = true,
                    Data = dockets,
                    Message = dockets.Count > 0 ? "Pending dockets retrieved successfully." : "No pending dockets found."
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<List<PendingDocketDto>>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}