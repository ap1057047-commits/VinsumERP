// ERP.Application/Handlers/GetDocketDetailsQueryHandler.cs
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;

namespace ERP.Application.Handlers
{
    public class GetDocketDetailsQueryHandler
    {
        private readonly ERPContext _context;

        public GetDocketDetailsQueryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<ApiResponseDto<DocketDetailsDto>> Handle(GetDocketDetailsQuery query)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(query.DocketNo) || query.DocketNo.Trim().Length < 8)
                {
                    return new ApiResponseDto<DocketDetailsDto>
                    {
                        Success = false,
                        Message = "Validation: Please check Docket No!"
                    };
                }

                // Check if bill is already prepared
                var checkBillSql = "SELECT COUNT(*) FROM BillDetail WHERE dwbno = @DocketNo AND Invoice_Type != 'C'";
                using (var checkCommand = _context.Database.GetDbConnection().CreateCommand())
                {
                    checkCommand.CommandText = checkBillSql;
                    checkCommand.Parameters.Add(new SqlParameter("@DocketNo", query.DocketNo));

                    await _context.Database.OpenConnectionAsync();
                    var billCount = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());
                    await _context.Database.CloseConnectionAsync();

                    if (billCount > 0)
                    {
                        return new ApiResponseDto<DocketDetailsDto>
                        {
                            Success = false,
                            Message = "Validation: Bill of this Docket is already prepared!"
                        };
                    }
                }

                // Get docket details
                DocketDetailsDto docket = null;

                var sql = @"
                    SELECT 
                        dwbno, 
                        UPPER(CONVERT(varchar, DWB_DATE, 106)) as Date,
                        (SELECT Branch_Code + ' - ' + Branch_Name + ' - ' + GSTIN FROM Branch_Master WHERE Branch_Code = ORIGIN) as Origin,
                        (SELECT Branch_Code + ' - ' + Branch_Name + ' - ' + GSTIN FROM Branch_Master WHERE Branch_Code = DESTINATION) as Destination,
                        (SELECT Code + ' - ' + Description FROM Booking_Basis_Mode WHERE Code = PAYMENT_TYPE) as Basis,
                        (SELECT customer_name FROM customer WHERE customer_code = shipper_code) as Shipper,
                        (SELECT customer_name FROM customer WHERE customer_code = CONSIGNEE_CODE) as Consignee,
                        (SELECT customer_name FROM customer WHERE customer_code = BILL_CUSTOMER_CODE) as Billing,
                        (SELECT code + ' - ' + Product_Name FROM Service_Mode WHERE code = product_code) as ProductCode,
                        servicemode, 
                        ACTUALWEIGHT, 
                        CHARGABLE_WEIGHT,
                        dwbid, 
                        DELIVERY_TIME, 
                        TOTAL_CHARGE,
                        (SELECT GSTIN FROM customer WHERE customer_code = BILL_CUSTOMER_CODE) as BillingGSTIN,
                        (SELECT StateNo FROM Branch_Master JOIN StateMaster ON (Branch_State = StateCode) WHERE Branch_Code = ORIGIN) as FromState,
                        (SELECT StateNo FROM Branch_Master JOIN StateMaster ON (Branch_State = StateCode) WHERE Branch_Code = DESTINATION) as ToState,
                        (SELECT StateNo FROM Customer JOIN StateMaster ON (STATE = StateCode) WHERE customer_code = BILL_CUSTOMER_CODE) as CustState
                    FROM DWB_DATA 
                    WHERE DWBNO = @DocketNo 
                        AND dwb_date >= '01JUL2017' 
                        AND origin = @BranchCode 
                        AND PAYMENT_TYPE IN ('PAID', 'FOD') 
                        AND ISNULL(TOTAL_CHARGE, 0) = 0";

                using (var command = _context.Database.GetDbConnection().CreateCommand())
                {
                    command.CommandText = sql;
                    command.Parameters.Add(new SqlParameter("@DocketNo", query.DocketNo));
                    command.Parameters.Add(new SqlParameter("@BranchCode", query.BranchCode));

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            docket = new DocketDetailsDto
                            {
                                DocketNo = reader[0]?.ToString(),
                                Date = reader[1]?.ToString(),
                                Origin = reader[2]?.ToString(),
                                Destination = reader[3]?.ToString(),
                                Basis = reader[4]?.ToString(),
                                Consignor = reader[5]?.ToString(),
                                Consignee = reader[6]?.ToString(),
                                Billing = reader[7]?.ToString(),
                                Mode = reader[8]?.ToString(),
                                ServiceMode = reader[9]?.ToString(),
                                ActualWeight = reader[10]?.ToString(),
                                ChargeableWeight = reader[11]?.ToString(),
                                DwbId = Convert.ToInt32(reader[12]),
                                DeliveryStatus = reader[13]?.ToString(),
                                FreightStatus = reader[14]?.ToString(),
                                TotalSumValue = reader[14]?.ToString(),
                                CustomerGSTIN = reader[15]?.ToString(),
                                FromState = reader[16]?.ToString(),
                                ToState = reader[17]?.ToString(),
                                CustomerState = reader[18]?.ToString()
                            };
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                if (docket == null)
                {
                    return new ApiResponseDto<DocketDetailsDto>
                    {
                        Success = false,
                        Message = "Validation: This Docket is already updated or does not belong to your branch. Only PAID & FOD can be updated!"
                    };
                }

                // Check if freight is already updated
                if (!string.IsNullOrWhiteSpace(docket.FreightStatus) && docket.FreightStatus.Trim() != "0")
                {
                    return new ApiResponseDto<DocketDetailsDto>
                    {
                        Success = false,
                        Message = "Docket Freight is already updated!",
                        Data = docket
                    };
                }

                // Get charges
                var charges = new List<ChargeDetailDto>();
                var chargesSql = @"
                    SELECT 
                        ChargeID,
                        ChargeDesc,
                        RangeFrom,
                        RangeTo,
                        MinCharge,
                        '0' as Amount 
                    FROM ChargesMaster 
                    WHERE ApplicableTo = 'Docket' 
                        AND Active = 'Y' 
                    ORDER BY LinkID, ChargeID";

                using (var chargeCommand = _context.Database.GetDbConnection().CreateCommand())
                {
                    chargeCommand.CommandText = chargesSql;

                    await _context.Database.OpenConnectionAsync();

                    using (var reader = await chargeCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            charges.Add(new ChargeDetailDto
                            {
                                ChargeID = reader["ChargeID"]?.ToString(),
                                ChargeDesc = reader["ChargeDesc"]?.ToString(),
                                RangeFrom = reader["RangeFrom"]?.ToString(),
                                RangeTo = reader["RangeTo"]?.ToString(),
                                MinCharge = reader["MinCharge"]?.ToString(),
                                Amount = reader["Amount"]?.ToString()
                            });
                        }
                    }

                    await _context.Database.CloseConnectionAsync();
                }

                docket.Charges = charges;

                string message = "Docket details retrieved successfully.";
                if (string.IsNullOrWhiteSpace(docket.CustomerGSTIN))
                {
                    message += " For this unregistered customer, the rate is under FCM!";
                }

                return new ApiResponseDto<DocketDetailsDto>
                {
                    Success = true,
                    Data = docket,
                    Message = message
                };
            }
            catch (Exception ex)
            {
                return new ApiResponseDto<DocketDetailsDto>
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }
    }
}