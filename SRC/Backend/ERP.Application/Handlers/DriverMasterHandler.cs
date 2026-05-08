using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text;
using System.Text.Json;

namespace ERP.Application.Handlers
{
    public class GetVehiclesHandler : IRequestHandler<GetVehiclesQuery, List<VehicleOption>>
    {
        private readonly ERPContext _context;

        public GetVehiclesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<VehicleOption>> Handle(GetVehiclesQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var list = new List<VehicleOption>
                {
                    new VehicleOption { Value = "", Label = "Select Vehicle" }
                };

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT DISTINCT Vehicle_no AS value FROM Vehicle_Master where IsActive <> 'N' and Vehicle_Type='OWN' ORDER BY Vehicle_no";

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var value = reader["value"]?.ToString();
                            list.Add(new VehicleOption { Value = value, Label = value });
                        }
                    }
                }

                return list;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class GetForemenHandler : IRequestHandler<GetForemenQuery, List<ForemanOption>>
    {
        private readonly ERPContext _context;

        public GetForemenHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<ForemanOption>> Handle(GetForemenQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var list = new List<ForemanOption>
                {
                    new ForemanOption { Value = "", Label = "Select Foreman" }
                };

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT ID, FOREMAN_NAME FROM FT_FOREMAN_MST WHERE ISACTIVE <> 'N' ORDER BY FOREMAN_NAME";

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            list.Add(new ForemanOption
                            {
                                Value = reader["ID"]?.ToString(),
                                Label = reader["FOREMAN_NAME"]?.ToString()
                            });
                        }
                    }
                }

                return list;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class GetDriverByDLHandler : IRequestHandler<GetDriverByDLQuery, Dictionary<string, object>?>
    {
        private readonly ERPContext _context;

        public GetDriverByDLHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string, object>?> Handle(GetDriverByDLQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                // Try Driver_Master first
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT TOP 1 * FROM Driver_Master WHERE DL_No = @dl";
                    cmd.Parameters.Add(new SqlParameter("@dl", request.DLNo ?? string.Empty));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            var obj = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                obj[reader.GetName(i)] = reader.GetValue(i);
                            }
                            return obj;
                        }
                    }
                }

                // Fallback to Driver_LicenseDetails
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT TOP 1 * FROM Driver_LicenseDetails WHERE license_number=@dl";
                    cmd.Parameters.Add(new SqlParameter("@dl", request.DLNo ?? string.Empty));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            var obj = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                obj[reader.GetName(i)] = reader.GetValue(i);
                            }
                            return obj;
                        }
                    }
                }

                return null;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class GetDriverListHandler : IRequestHandler<GetDriverListQuery, List<Dictionary<string, object>>>
    {
        private readonly ERPContext _context;

        public GetDriverListHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<Dictionary<string, object>>> Handle(GetDriverListQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var list = new List<Dictionary<string, object>>();

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"select DM.DRIVER_ID,DM.DRIVER_NAME,FM.FOREMAN_NAME,DM.VEHICLE_NO,DM.CARD_NO,DM.AADHAR_CARD_NO,DM.MOBILE_NO,DM.DL_NO,
                                      CONVERT(VARCHAR,DM.Driver_DOB,106) AS DOB, CONVERT(VARCHAR,DM.DL_ISSUE_DATE,106) AS DL_ISSUE_DATE,
                                      CONVERT(VARCHAR,DM.DL_VALID_UPTO,106) AS DL_VALID_UPTO,DM.ADDRESS,
                                      CASE WHEN DM.DRIVER_STATUS ='Y' THEN 'YES' ELSE 'NO' END AS ACTIVE_STATUS,
                                      CASE WHEN DM.BLACK_LISTED ='N' THEN 'No' ELSE 'Yes' END AS BLACK_LISTED_STATUS,DM.BalackList_Reason
                                     From DRIVER_MASTER DM 
                                     LEFT JOIN FT_FOREMAN_MST FM ON FM.ID = DM.Foreman_id
                                     ORDER BY DM.DRIVER_ID";

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var obj = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                obj[reader.GetName(i)] = reader.GetValue(i);
                            }
                            list.Add(obj);
                        }
                    }
                }

                return list;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class FetchAndInsertDLHandler : IRequestHandler<FetchAndInsertDLCommand, LicenseFetchResponse>
    {
        public async Task<LicenseFetchResponse> Handle(FetchAndInsertDLCommand request, CancellationToken cancellationToken)
        {
            string apiUrl = "https://kyc-api.surepass.io/api/v1/driving-license/driving-license";
            string bearerToken = "eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJmcmVzaCI6ZmFsc2UsImlhdCI6MTcxODk1NDg3MSwianRpIjoiODhmYjY2MTYtYzgzMS00NDQwLTg4NmMtMjQ5MTY3NmY2ODdlIiwidHlwZSI6ImFjY2VzcyIsImlkZW50aXR5IjoiZGV2LnZpbnN1bWF4cHJlc3NAc3VyZXBhc3MuaW8iLCJuYmYiOjE3MTg5NTQ4NzEsImV4cCI6MjM0OTY3NDg3MSwiZW1haWwiOiJ2aW5zdW1heHByZXNzQHN1cmVwYXNzLmlvIiwidGVuYW50X2lkIjoibWFpbiIsInVzZXJfY2xhaW1zIjp7InNjb3BlcyI6WyJ1c2VyIl19fQ.aWDaJDTkQa4fRGDP7jUPXSg-5s2EjrpnuV7HFYDHTmY";

            var payload = new { id_number = request.DLNo, dob = request.Dob };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", bearerToken);
                var resp = await client.PostAsync(apiUrl, content, cancellationToken);
                var respStr = await resp.Content.ReadAsStringAsync(cancellationToken);

                if (!resp.IsSuccessStatusCode)
                {
                    throw new HttpRequestException($"API call failed: {respStr}");
                }

                return new LicenseFetchResponse { ResponseData = respStr };
            }
        }
    }

    public class CreateDriverHandler : IRequestHandler<CreateDriverCommand, DriverCreateResponse>
    {
        private readonly ERPContext _context;

        public CreateDriverHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DriverCreateResponse> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                // Compute next Driver_ID
                int driverId = 2001;
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT ISNULL((SELECT MAX(Driver_ID)+1 FROM Driver_Master),2001) AS Driver_ID";
                    var result = await cmd.ExecuteScalarAsync(cancellationToken);
                    if (result != null) driverId = Convert.ToInt32(result);
                }

                // Insert driver
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"INSERT INTO Driver_Master
                                      (Driver_ID, Branch_Code, Driver_Name, Vehicle_no,Card_no, Father_Name, DL_No, DL_Issue_Date, 
                                       DL_Valid_Upto, Issue_Authority, Address, Driver_DOB, Aadhar_Card_No, Mobile_No, 
                                       Foreman_name, Foreman_id, Created_By, Created_Date, Black_Listed, Driver_Status, DL_Doc_File)
                                      VALUES
                                      (@Driver_ID,@Branch_Code,@Driver_Name,@Vehicle_no,@Card_no,@Father_Name,@DL_No,@DL_Issue_Date,
                                      @DL_Valid_Upto,@Issue_Authority,@Address,@Driver_DOB,@Aadhar_Card_No,@Mobile_No,@Foreman_name,@Foreman_id,@Created_By,GETDATE(),@Black_Listed,@Driver_Status,@DL_Doc_File)";

                    cmd.Parameters.Add(new SqlParameter("@Driver_ID", driverId));
                    cmd.Parameters.Add(new SqlParameter("@Branch_Code", request.BranchCode ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Driver_Name", request.Driver_Name ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Vehicle_no", request.Vehicle_no ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Card_no", request.Card_no ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Father_Name", request.Father_Name ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@DL_No", request.DL_No ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@DL_Issue_Date", string.IsNullOrEmpty(request.DL_Issue_Date) ? DBNull.Value : request.DL_Issue_Date));
                    cmd.Parameters.Add(new SqlParameter("@DL_Valid_Upto", string.IsNullOrEmpty(request.DL_Valid_Upto) ? DBNull.Value : request.DL_Valid_Upto));
                    cmd.Parameters.Add(new SqlParameter("@Issue_Authority", request.Issue_Authority ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Address", request.Address ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Driver_DOB", string.IsNullOrEmpty(request.DL_Issue_Date) ? DBNull.Value : request.DL_Issue_Date));
                    cmd.Parameters.Add(new SqlParameter("@Aadhar_Card_No", request.Aadhar ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Mobile_No", request.Mobile_No ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Foreman_name", ""));
                    cmd.Parameters.Add(new SqlParameter("@Foreman_id", request.Foreman_id ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Created_By", request.UserCode ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Black_Listed", request.Black_Listed ?? "N"));
                    cmd.Parameters.Add(new SqlParameter("@Driver_Status", request.Driver_Status ?? "Y"));
                    cmd.Parameters.Add(new SqlParameter("@DL_Doc_File", request.DL_Doc_File ?? ""));

                    await cmd.ExecuteNonQueryAsync(cancellationToken);
                }

                return new DriverCreateResponse { Success = true, DriverId = driverId };
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class UpdateDriverHandler : IRequestHandler<UpdateDriverCommand, DriverUpdateResponse>
    {
        private readonly ERPContext _context;

        public UpdateDriverHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<DriverUpdateResponse> Handle(UpdateDriverCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"UPDATE Driver_Master SET Driver_Name=@Driver_Name, Card_no=@Card_no, Father_Name=@Father_Name, 
                                      DL_Issue_Date=@DL_Issue_Date, DL_Valid_Upto=@DL_Valid_Upto, Issue_Authority=@Issue_Authority, 
                                      Address=@Address, Aadhar_Card_No=@Aadhar_Card_No, Mobile_No=@Mobile_No, Vehicle_no=@Vehicle_no, 
                                      Foreman_id=@Foreman_id, Black_Listed=@Black_Listed, Driver_Status=@Driver_Status 
                                      WHERE DL_No=@DL_No";

                    cmd.Parameters.Add(new SqlParameter("@Driver_Name", request.Driver_Name ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Card_no", request.Card_no ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Father_Name", request.Father_Name ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@DL_Issue_Date", string.IsNullOrEmpty(request.DL_Issue_Date) ? DBNull.Value : request.DL_Issue_Date));
                    cmd.Parameters.Add(new SqlParameter("@DL_Valid_Upto", string.IsNullOrEmpty(request.DL_Valid_Upto) ? DBNull.Value : request.DL_Valid_Upto));
                    cmd.Parameters.Add(new SqlParameter("@Issue_Authority", request.Issue_Authority ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Address", request.Address ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Aadhar_Card_No", request.Aadhar ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Mobile_No", request.Mobile_No ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Vehicle_no", request.Vehicle_no ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Foreman_id", request.Foreman_id ?? ""));
                    cmd.Parameters.Add(new SqlParameter("@Black_Listed", request.Black_Listed ?? "N"));
                    cmd.Parameters.Add(new SqlParameter("@Driver_Status", request.Driver_Status ?? "Y"));
                    cmd.Parameters.Add(new SqlParameter("@DL_No", request.DL_No ?? ""));

                    var affected = await cmd.ExecuteNonQueryAsync(cancellationToken);

                    if (affected == 0)
                    {
                        throw new KeyNotFoundException("Driver not found");
                    }

                    return new DriverUpdateResponse { Success = true };
                }
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }
}
