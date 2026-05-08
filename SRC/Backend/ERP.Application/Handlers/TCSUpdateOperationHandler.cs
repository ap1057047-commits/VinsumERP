using ERP.Application.Commands;
using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace ERP.Application.Handlers
{
    public class TCSUpdateOperationHandler : IRequestHandler<GetFullTcsDetailsQuery, TcsDetailsForUpdateResponse>,
        IRequestHandler<TCSUpdateOperationCommand, CommonResponse>,
        IRequestHandler<DeleteTCSDetailsCommand, CommonResponse>
    {
        private readonly ERPContext _context;

        public TCSUpdateOperationHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<TcsDetailsForUpdateResponse> Handle(GetFullTcsDetailsQuery request, CancellationToken ct)
        {
            try
            {

                // Query 1: TCS Entry
                var tcsSql = @"SELECT Origin, Destination, format(Date,'dd/MMM/yyyy') as TCSDate, trim(Vehicle_no) VehicleNo, 
                       tcs_type TcsType, Vehicle_type VehicleType, mode, Driver_name DriverName, CONVERT(VARCHAR, Driver_no) DriverNo, Ownername, Ownerno, 
                       vehiclecapacity, TCSWeight, touching_point TouchingPoint, remark, Via1, Via2, Via3, 
                       Via4, Via5, SEAL_NO SealNo, WEIGHBRIDGE_WEIGHT WeighbridgeWeight, Payment_Type PaymentType, Updown_Trip  UpdownTrip
                       FROM tcs_entry WHERE TCS_NO = @TcsNo";



                var tcsData = await _context.Database
                         .SqlQueryRaw<TCSDetails>(tcsSql, new SqlParameter("@TcsNo", request.request.TCSNumber))
                         .ToListAsync(ct);


                // Query 2: Vehicle & Vendor Details
                var vehicleSql = @"SELECT vehicle_owner_name VehicleOwnerName, mobile_no VehicleOwnerMobileNumber, 
                           CONVERT(VARCHAR, v.Vendor_Code) + '>' + ISNULL(NULLIF(pan_no,''), '0000') as VendorPanNumber, 
                           VENDOR_NAME VendorName, 
                           ISNULL(LTRIM(RTRIM(VEHICLE_SIZE)) + '>' + LTRIM(RTRIM(CAPACITY)), '>') as VehicleSize 
                           FROM Vehicle_Master v
                           LEFT JOIN VENDOR_Master vm ON v.Vendor_Code = vm.VENDOR_CODE 
                           WHERE vehicle_no ='" + tcsData.FirstOrDefault().VehicleNo.Trim() + "'";

                var vehicleData = await _context.Database
                             .SqlQueryRaw<VehicleVendorDetails>(vehicleSql, new SqlParameter("@VehicleNo", tcsData.FirstOrDefault().VehicleNo.Trim()))
                             .ToListAsync(ct);

                return new TcsDetailsForUpdateResponse
                {
                    TcsData = tcsData.FirstOrDefault(),
                    VehicleData = vehicleData.FirstOrDefault()
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<CommonResponse> Handle(TCSUpdateOperationCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {

                using (var conn = _context.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "sp_UpdateTcsEntry";

                    cmd.Parameters.Add(new SqlParameter("@TcsNo", request.TcsNo));
                    cmd.Parameters.Add(new SqlParameter("@ToBranch", request.ToBranch));
                    cmd.Parameters.Add(new SqlParameter("@VehicleType", request.VehicleType));
                    cmd.Parameters.Add(new SqlParameter("@VehicleNumberFull", request.VehicleNumber));
                    cmd.Parameters.Add(new SqlParameter("@DriverName", request.DriverName));
                    cmd.Parameters.Add(new SqlParameter("@DriverNo", request.DriverNo));
                    cmd.Parameters.Add(new SqlParameter("@OwnerName", request.OwnerName));
                    cmd.Parameters.Add(new SqlParameter("@OwnerNo", request.OwnerNo));
                    cmd.Parameters.Add(new SqlParameter("@VehicleSizeFull", request.VehicleSize));
                    cmd.Parameters.Add(new SqlParameter("@Remark", request.Remark));
                    cmd.Parameters.Add(new SqlParameter("@UserCode", request.UserCode));
                    cmd.Parameters.Add(new SqlParameter("@TcsType", request.TcsType));
                    cmd.Parameters.Add(new SqlParameter("@TouchingPoint", request.TouchingPoint));
                    cmd.Parameters.Add(new SqlParameter("@UpdownStatus", request.UpdownStatus));
                    cmd.Parameters.Add(new SqlParameter("@PaymentTypeInput", request.PaymentTypeInput));
                    cmd.Parameters.Add(new SqlParameter("@Via1", request.Via1));
                    cmd.Parameters.Add(new SqlParameter("@Via2", request.Via2));
                    cmd.Parameters.Add(new SqlParameter("@Via3", request.Via3));
                    cmd.Parameters.Add(new SqlParameter("@Via4", request.Via4));
                    cmd.Parameters.Add(new SqlParameter("@Via5", request.Via5));
                    await conn.OpenAsync(cancellationToken);

                    // Executes the SP and checks if the 'Success' column returned 1
                    var result = await cmd.ExecuteScalarAsync(cancellationToken);

                    response.IsSuccess = Convert.ToBoolean(result);
                    response.Message = "TCS Details Updated Successfully";
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;
        }



        public async Task<CommonResponse> Handle(DeleteTCSDetailsCommand request, CancellationToken cancellationToken)
        {
            CommonResponse response = new CommonResponse();

            try
            {

                using (var conn = _context.Database.GetDbConnection())
                {
                    var cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "sp_delete_tcs_details";

                    cmd.Parameters.Add(new SqlParameter("@ip_tcsno", request.TcsNo));



                    await conn.OpenAsync(cancellationToken);
                     
                    var result = await cmd.ExecuteNonQueryAsync(cancellationToken);

                    response.IsSuccess = Convert.ToBoolean(result);
                    response.Message = "TCS Details deleted Successfully";
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = ex.Message.ToString();
            }

            return response;

        }


    }
}
 
