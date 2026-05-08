using ERP.Application.DTOs;
using ERP.Application.Queries;
using ERP.Application.Commands;
using ERP.Infrastructure.Data;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;

namespace ERP.Application.Handlers
{
    public class GetVehicleTrackingBranchesHandler : IRequestHandler<GetVehicleTrackingBranchesQuery, List<VehicleTrackingBranchOption>>
    {
        private readonly ERPContext _context;

        public GetVehicleTrackingBranchesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<VehicleTrackingBranchOption>> Handle(GetVehicleTrackingBranchesQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var list = new List<VehicleTrackingBranchOption>();

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT BRANCH_CODE VAL, BRANCH_CODE+' > '+BRANCH_NAME TEXT FROM BRANCH_MASTER WHERE ISACTIVE='Y' ORDER BY 1";

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            list.Add(new VehicleTrackingBranchOption
                            {
                                VAL = reader["VAL"]?.ToString(),
                                TEXT = reader["TEXT"]?.ToString()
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

    public class GetVehicleTrackingVehiclesHandler : IRequestHandler<GetVehicleTrackingVehiclesQuery, List<string>>
    {
        private readonly ERPContext _context;

        public GetVehicleTrackingVehiclesHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<List<string>> Handle(GetVehicleTrackingVehiclesQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var list = new List<string>();

                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"
SELECT DISTINCT VEHICLE_NO VAL FROM (
  SELECT A.VEHICLE_NO FROM TCS_ENTRY A
    WHERE A.RECEIVED_BY IS NULL
      AND NOT EXISTS (SELECT 1 FROM VEHICLE_TRACKING_HDR C WHERE A.TCS_NO=C.TCS_NO)
      AND NOT EXISTS (SELECT 1 FROM GPS_TCS_DATA B WHERE A.TCS_NO=B.TCS_NO)
      AND CAST(A.CREATED_ON AS DATE) >= CAST(GETDATE()-10 AS DATE)
      AND A.tcs_type='TC' AND A.Mode='ROAD'
      AND UPPER(A.VEHICLE_NO) LIKE @prefix + '%'
  UNION
  SELECT VEHICLE_NO FROM VEHICLE_TRACKING_HDR WHERE ARRIVED_ON IS NULL AND UPPER(VEHICLE_NO) LIKE @prefix + '%'
  UNION
  SELECT D.VEHICLE_NO FROM FLEET_ENTRY D
    WHERE D.RECEIVED_BY IS NULL
      AND NOT EXISTS (SELECT 1 FROM VEHICLE_TRACKING_HDR C WHERE D.FLEET_NO=C.TCS_NO)
      AND NOT EXISTS (SELECT 1 FROM GPS_TCS_DATA B WHERE D.FLEET_NO=B.TCS_NO)
      AND CAST(D.CREATED_ON AS DATE) >= CAST(GETDATE()-20 AS DATE)
      AND UPPER(D.VEHICLE_NO) LIKE @prefix + '%'
) t
ORDER BY 1";

                    cmd.Parameters.Add(new SqlParameter("@prefix", (request.Prefix ?? string.Empty).ToUpper()));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        while (await reader.ReadAsync(cancellationToken))
                        {
                            var v = reader["VAL"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(v)) list.Add(v);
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

    public class SaveVehicleTrackingHandler : IRequestHandler<SaveVehicleTrackingCommand, VehicleTrackingSaveResponse>
    {
        private readonly ERPContext _context;

        public SaveVehicleTrackingHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<VehicleTrackingSaveResponse> Handle(SaveVehicleTrackingCommand request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                string trackingNumber = request.TrackingId ?? string.Empty;

                // Generate tracking number if not provided
                if (string.IsNullOrWhiteSpace(trackingNumber))
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "SELECT ISNULL(MAX(CAST(SUBSTRING(ISNULL(TRACKING_ID,'1'),3,7) AS INT)),0)+1 FROM VEHICLE_TRACKING_HDR";
                        var nextObj = await cmd.ExecuteScalarAsync(cancellationToken);
                        var next = 0;
                        if (nextObj != null && int.TryParse(nextObj.ToString(), out var n)) next = n;

                        if (next <= 9) trackingNumber = "TI000000" + next;
                        else if (next <= 99) trackingNumber = "TI00000" + next;
                        else if (next <= 999) trackingNumber = "TI0000" + next;
                        else if (next <= 9999) trackingNumber = "TI000" + next;
                        else trackingNumber = "TI" + next.ToString().PadLeft(7, '0');
                    }
                }

                // Compute weight loss
                int? wtCap = null, ldWt = null;
                if (int.TryParse(request.WtCapacity, out var a)) wtCap = a;
                if (int.TryParse(request.LoadWt, out var b)) ldWt = b;
                int? wtLoss = null;
                if (wtCap.HasValue && ldWt.HasValue) wtLoss = wtCap.Value - ldWt.Value;

                // Parse dates
                DateTime? departedOn = null, arrivedOn = null;
                if (!string.IsNullOrWhiteSpace(request.DepartedOn))
                {
                    if (DateTime.TryParseExact(request.DepartedOn, "dd/MMM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        departedOn = dt;
                    else if (DateTime.TryParse(request.DepartedOn, out var dt2))
                        departedOn = dt2;
                }
                if (!string.IsNullOrWhiteSpace(request.ArrivedOn))
                {
                    if (DateTime.TryParseExact(request.ArrivedOn, "dd/MMM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt3))
                        arrivedOn = dt3;
                    else if (DateTime.TryParse(request.ArrivedOn, out var dt4))
                        arrivedOn = dt4;
                }

                // Insert header if new
                if (string.IsNullOrWhiteSpace(request.TrackingId))
                {
                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"INSERT INTO VEHICLE_TRACKING_HDR
                                          (TRACKING_ID, VEHICLE_NO, VEHICLE_TYPE, CONTACT_NO, WT_CAPACITY, LOAD_WT, WT_SLIP, FROM_BRANCH, TO_BRANCH, TARGET_HOURS, RUNED_HOURS, DEPARTED_ON, ARRIVED_ON, REMARKS, WEIGHT_LOSS, TCS_NO)
                                          VALUES
                                          (@trackingId,@vehicleNo,@vehicleType,@contactNo,@wtCapacity,@loadWt,@wtSlip,@fromBranch,@toBranch,@targetHours,@runedHours,@departedOn,@arrivedOn,@remarks,@weightLoss,@tcsNo)";

                        cmd.Parameters.Add(new SqlParameter("@trackingId", trackingNumber));
                        cmd.Parameters.Add(new SqlParameter("@vehicleNo", request.VehicleNo ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@vehicleType", request.VehicleType ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@contactNo", request.ContactNo ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@wtCapacity", request.WtCapacity ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@loadWt", request.LoadWt ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@wtSlip", request.WtSlip ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@fromBranch", request.Origin ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@toBranch", request.Destination ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@targetHours", request.TargetTransit ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@runedHours", DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@departedOn", (object?)departedOn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@arrivedOn", (object?)arrivedOn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@remarks", request.Remarks ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@weightLoss", wtLoss.HasValue ? (object)wtLoss.Value : DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@tcsNo", request.TcsNo ?? string.Empty));

                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                }

                // Update header if arrived
                if (arrivedOn.HasValue && departedOn.HasValue)
                {
                    var hours = Convert.ToInt32((arrivedOn.Value - departedOn.Value).TotalHours);

                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"UPDATE VEHICLE_TRACKING_HDR SET ARRIVED_ON=@arrivedOn, RUNED_HOURS=@hours 
                                          WHERE TRACKING_ID=@trackingId AND VEHICLE_NO=@vehicleNo AND TO_BRANCH=@toBranch AND FROM_BRANCH=@fromBranch";

                        cmd.Parameters.Add(new SqlParameter("@arrivedOn", arrivedOn.Value));
                        cmd.Parameters.Add(new SqlParameter("@hours", hours));
                        cmd.Parameters.Add(new SqlParameter("@trackingId", trackingNumber));
                        cmd.Parameters.Add(new SqlParameter("@vehicleNo", request.VehicleNo ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@toBranch", request.Destination ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@fromBranch", request.Origin ?? string.Empty));

                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                }

                // Handle detail insert if provided
                if (request.Detail != null && (!string.IsNullOrWhiteSpace(request.Detail.TrackDate) || !string.IsNullOrWhiteSpace(request.Detail.ReachedAt)))
                {
                    DateTime detailTrackDate;
                    if (!DateTime.TryParseExact(request.Detail.TrackDate ?? string.Empty, "dd/MMM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out detailTrackDate) &&
                        !DateTime.TryParse(request.Detail.TrackDate ?? string.Empty, out detailTrackDate))
                    {
                        detailTrackDate = departedOn ?? DateTime.Now;
                    }
                    int hours = departedOn.HasValue ? Convert.ToInt32((detailTrackDate - departedOn.Value).TotalHours) : 0;

                    string? ext = null;
                    string? filePath = null;
                    if (!string.IsNullOrWhiteSpace(request.Detail.ImageBase64) && !string.IsNullOrWhiteSpace(request.Detail.ImageName))
                    {
                        var bytes = Convert.FromBase64String(request.Detail.ImageBase64);
                        ext = Path.GetExtension(request.Detail.ImageName);
                        var folder = "D:\\VehicleTrackDocs\\";
                        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                        var fname = trackingNumber + ext;
                        filePath = Path.Combine(folder, fname);
                        await File.WriteAllBytesAsync(filePath, bytes, cancellationToken);
                    }

                    using (var cmd = connection.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"INSERT INTO [dbo].[VEHICLE_TRACKING_DTL] 
                                          ([TRACKING_ID],[VEHICLE_NO],[VEHICLE_TYPE],[FROM_BRANCH],[TO_BRANCH],[REACHED_AT],[RUNED_HOURS],[TRACK_DATE_TIME],[REMARKS],[CREATED_BY],[image_type],[filePath])
                                          VALUES
                                          (@trackingId,@vehicleNo,@vehicleType,@fromBranch,@toBranch,@reachedAt,@runedHours,@trackDateTime,@remarks,@createdBy,@imageType,@filePath)";

                        cmd.Parameters.Add(new SqlParameter("@trackingId", trackingNumber));
                        cmd.Parameters.Add(new SqlParameter("@vehicleNo", request.VehicleNo ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@vehicleType", request.VehicleType ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@fromBranch", request.Origin ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@toBranch", request.Destination ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@reachedAt", request.Detail.ReachedAt ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@runedHours", hours));
                        cmd.Parameters.Add(new SqlParameter("@trackDateTime", detailTrackDate.ToString("dd/MMM/yyyy HH:mm")));
                        cmd.Parameters.Add(new SqlParameter("@remarks", request.Detail.Remarks ?? string.Empty));
                        cmd.Parameters.Add(new SqlParameter("@createdBy", request.CreatedBy ?? "api"));
                        cmd.Parameters.Add(new SqlParameter("@imageType", (object?)ext ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@filePath", (object?)filePath ?? DBNull.Value));

                        await cmd.ExecuteNonQueryAsync(cancellationToken);
                    }
                }

                await transaction.CommitAsync(cancellationToken);

                return new VehicleTrackingSaveResponse { Success = true, TrackingId = trackingNumber };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class GetVehicleTrackingEntryHandler : IRequestHandler<GetVehicleTrackingEntryQuery, VehicleTrackingEntryResponse>
    {
        private readonly ERPContext _context;

        public GetVehicleTrackingEntryHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<VehicleTrackingEntryResponse> Handle(GetVehicleTrackingEntryQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                var response = new VehicleTrackingEntryResponse();

                // Try to find an open tracking header
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"SELECT TRACKING_ID,VEHICLE_TYPE,CONTACT_NO,FLOOR(WT_CAPACITY) WT_CAPACITY,FLOOR(LOAD_WT) LOAD_WT,WT_SLIP,FROM_BRANCH,TO_BRANCH,TARGET_HOURS,RUNED_HOURS,
                                      CONVERT(VARCHAR,FORMAT(DEPARTED_ON,'dd/MMM/yyyy HH:mm')) DEPARTED_ON,REMARKS,TCS_NO, DOCK_LOAD_TIME, CONVERT(VARCHAR(5), TOTAL_LOAD_TIME, 108) TOTAL_LOAD_TIME, DEPS
                                      FROM VEHICLE_TRACKING_HDR WHERE VEHICLE_NO=@vehicleNo AND ARRIVED_ON IS NULL";

                    cmd.Parameters.Add(new SqlParameter("@vehicleNo", (request.VehicleNo ?? string.Empty).Trim().ToUpper()));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            // read header values into locals and close reader before running detail query
                            var trackingIdObj = reader["TRACKING_ID"];
                            var headerTrackingId = trackingIdObj?.ToString() ?? string.Empty;
                            var header = new
                            {
                                TrackingId = headerTrackingId,
                                VehicleType = reader["VEHICLE_TYPE"],
                                ContactNo = reader["CONTACT_NO"],
                                WtCapacity = reader["WT_CAPACITY"],
                                LoadWt = reader["LOAD_WT"],
                                WtSlip = reader["WT_SLIP"],
                                Origin = reader["FROM_BRANCH"],
                                Destination = reader["TO_BRANCH"],
                                TargetHours = reader["TARGET_HOURS"],
                                RunedHours = reader["RUNED_HOURS"],
                                DepartedOn = reader["DEPARTED_ON"],
                                Remarks = reader["REMARKS"],
                                TcsNo = reader["TCS_NO"],
                                DockLoadTime = reader["DOCK_LOAD_TIME"],
                                TotalLoadTime = reader["TOTAL_LOAD_TIME"],
                                Deps = reader["DEPS"],
                                HdnTrackingID = headerTrackingId,
                                ChkDataHidden = "Y"
                            };

                            response.Header = header;
                            // close reader by exiting using block then fetch details below
                        }
                        else
                        {
                            // no open header
                            // reader will be closed by using
                        }
                    }

                    // if header was found, fetch details separately (reader is closed now)
                    if (response.Header != null)
                    {
                        var details = new List<object>();
                        using (var detailCmd = connection.CreateCommand())
                        {
                            detailCmd.CommandText = @"SELECT REACHED_AT, CONVERT(VARCHAR,FORMAT(TRACK_DATE_TIME,'dd/MMM/yyyy HH:mm')) TRACK_DATE_TIME, REMARKS, image_type, filePath, RUNED_HOURS 
                                                        FROM VEHICLE_TRACKING_DTL WHERE TRACKING_ID=@trackingId AND VEHICLE_NO=@vehicleNo";
                            detailCmd.Parameters.Add(new SqlParameter("@trackingId", response.Header.GetType().GetProperty("TrackingId").GetValue(response.Header) ?? string.Empty));
                            detailCmd.Parameters.Add(new SqlParameter("@vehicleNo", (request.VehicleNo ?? string.Empty).Trim().ToUpper()));

                            using (var detailReader = await detailCmd.ExecuteReaderAsync(cancellationToken))
                            {
                                while (await detailReader.ReadAsync(cancellationToken))
                                {
                                    details.Add(new
                                    {
                                        ReachedAt = detailReader["REACHED_AT"],
                                        TrackDate = detailReader["TRACK_DATE_TIME"],
                                        Remarks = detailReader["REMARKS"],
                                        ImageType = detailReader["image_type"],
                                        FilePath = detailReader["filePath"],
                                        RunedHours = detailReader["RUNED_HOURS"]
                                    });
                                }
                            }
                        }

                        response.Details = details;
                        return response;
                    }
                }

                // If no open header, return suggestion from TCS_ENTRY / FLEET_ENTRY
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"SELECT A.ORIGIN,A.DESTINATION,CASE WHEN A.VEHICLE_TYPE='MO' THEN 'MARKET' WHEN A.VEHICLE_TYPE='VO' THEN 'VENDOR' ELSE 'OWN'END VEHICLE_TYPE,
                                      A.OWNERNO,FLOOR(A.TCSWEIGHT) TCSWEIGHT,CONVERT(VARCHAR,FORMAT(A.CREATED_ON,'dd/MMM/yyyy HH:mm'))CREATED_ON,A.TCS_NO TCS_NO,ISNULL(B.HOURS,0) HOURS,FLOOR(VM.carring_cap) carring_cap FROM TCS_ENTRY A LEFT JOIN 
                                      BRANCH_DISTANCE_KM B ON A.Origin=B.BRANCH_FROM  AND A.Destination =B.BRANCH_TO JOIN VEHICLE_MASTER VM  ON VM.Vehicle_no =A.Vehicle_no
                                      WHERE UPPER(A.VEHICLE_NO)=@vehicleNo AND RECEIVED_BY IS NULL
                                      UNION
                                      SELECT A.ORIGIN,A.DESTINATION,CASE WHEN A.FLEET_TYPE='Local' THEN 'Local' WHEN A.FLEET_TYPE='Feeder' THEN 'Feeder' ELSE 'OWN'END VEHICLE_TYPE,
                                      A.DRIVER_NO,FLOOR(A.FLEET_WEIGHT) TCSWEIGHT,CONVERT(VARCHAR,FORMAT(A.CREATED_ON,'dd/MMM/yyyy HH:mm'))CREATEDON,A.FLEET_NO TCS_NO,ISNULL(B.HOURS,0) HOURS,FLOOR(VM.carring_cap) carring_cap 
                                      FROM FLEET_ENTRY A 
                                      LEFT JOIN BRANCH_DISTANCE_KM B ON A.Origin=B.BRANCH_FROM  AND A.Destination =B.BRANCH_TO
                                      JOIN VEHICLE_MASTER VM  ON VM.Vehicle_no =A.Vehicle_no
                                      WHERE UPPER(A.VEHICLE_NO)=@vehicleNo AND RECEIVED_BY IS NULL";

                    cmd.Parameters.Add(new SqlParameter("@vehicleNo", (request.VehicleNo ?? string.Empty).Trim().ToUpper()));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            response.Suggestion = new
                            {
                                VehicleType = reader["VEHICLE_TYPE"],
                                LoadWt = reader["TCSWEIGHT"],
                                Origin = reader["ORIGIN"],
                                Destination = reader["DESTINATION"],
                                CreatedOn = reader["CREATED_ON"],
                                TcsNo = reader["TCS_NO"],
                                Hours = reader["HOURS"],
                                CarryingCap = reader["carring_cap"],
                                OwnerNo = reader["OWNERNO"],
                                HdnTrackingID = "N",
                                ChkDataHidden = "N"
                            };
                        }
                    }
                }

                return response;
            }
            finally
            {
                if (!wasOpen) await connection.CloseAsync();
            }
        }
    }

    public class GetVehicleTrackingDownloadHandler : IRequestHandler<GetVehicleTrackingDownloadQuery, VehicleTrackingDownloadResponse?>
    {
        private readonly ERPContext _context;

        public GetVehicleTrackingDownloadHandler(ERPContext context)
        {
            _context = context;
        }

        public async Task<VehicleTrackingDownloadResponse?> Handle(GetVehicleTrackingDownloadQuery request, CancellationToken cancellationToken)
        {
            var connection = _context.Database.GetDbConnection();
            var wasOpen = connection.State == ConnectionState.Open;
            if (!wasOpen) await connection.OpenAsync(cancellationToken);

            try
            {
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = @"SELECT image_type, filePath FROM VEHICLE_TRACKING_DTL WHERE TRACKING_ID=@trackingId AND REACHED_AT=@reachedAt AND TRACK_DATE_TIME=@trackDate";
                    cmd.Parameters.Add(new SqlParameter("@trackingId", request.TrackingId ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@reachedAt", request.ReachedAt ?? string.Empty));
                    cmd.Parameters.Add(new SqlParameter("@trackDate", request.TrackDate ?? string.Empty));

                    using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
                    {
                        if (await reader.ReadAsync(cancellationToken))
                        {
                            var path = reader["filePath"]?.ToString();
                            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                            {
                                var bytes = await File.ReadAllBytesAsync(path, cancellationToken);
                                return new VehicleTrackingDownloadResponse
                                {
                                    FileBytes = bytes,
                                    FileName = Path.GetFileName(path)
                                };
                            }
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
}
