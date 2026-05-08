
using System.Text.Json.Serialization;

namespace ERP.Application.DTOs
{
    public class ConnectivityReportZoneDto
    {
        public string Zone { get; set; } = string.Empty;
    }
    public class ConnectivityReportZoneBranchRequst
    {
        public string BranchType { get; set; } = string.Empty;
        public string EmpId { get; set; } = string.Empty;
        public List<string>? ZoneList { get; set; }
    }

    public class ConnectivityReportBranchDetailsDto
    {
        public string Branch_Code { get; set; } = string.Empty;

        public string Branch { get; set; } = string.Empty;
    }
    public class ConnectivityReportExpoertRequst
    {
        public List<string> BranchCode { get; set; }
        public string StockType { get; set; } = string.Empty;

    }

    public class ConnectivityReportFeildDto

    {
        [JsonPropertyName("DWB No")]
        public string DwbNo { get; set; } = string.Empty;

        [JsonPropertyName("Consignor_Name")]
        public string ConsignorName { get; set; } = string.Empty;

        [JsonPropertyName("Consginee_Name")]
        public string ConsigneeName { get; set; } = string.Empty;

        [JsonPropertyName("Type of Stock")]
        public string TypeOfStock { get; set; } = string.Empty;

        [JsonPropertyName("Booking Date")]
        public string? BookingDate { get; set; }

        [JsonPropertyName("Actual Builty Date")]
        public string? ActualBuiltyDate { get; set; }

        [JsonPropertyName("Origin Zone")]
        public string OriginZone { get; set; } = string.Empty;

        [JsonPropertyName("Origin")]
        public string Origin { get; set; } = string.Empty;

        [JsonPropertyName("Destination Zone")]
        public string DestinationZone { get; set; } = string.Empty;

        [JsonPropertyName("Destination")]
        public string Destination { get; set; } = string.Empty;

        [JsonPropertyName("Booking Basis")]
        public string BookingBasis { get; set; } = string.Empty;

        [JsonPropertyName("Mode")]
        public string Mode { get; set; } = string.Empty;

        [JsonPropertyName("Act. Wt.")]
        public string? ActualWeight { get; set; }

        [JsonPropertyName("Pkgs")]
        public string? Pkgs { get; set; }

        [JsonPropertyName("QTY")]
        public string? Qty { get; set; }

        [JsonPropertyName("Received Date")]
        public string? ReceivedDate { get; set; }

        [JsonPropertyName("At Rest Days")]
        public string? AtRestDays { get; set; }

        [JsonPropertyName("Current Location")]
        public string CurrentLocation { get; set; } = string.Empty;

        [JsonPropertyName("Zone")]
        public string Zone { get; set; } = string.Empty;

        [JsonPropertyName("Status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("POD Status")]
        public string PodStatus { get; set; } = string.Empty;
    }

    public class ApiResponseNew<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public object Errors { get; set; }
        public int StatusCode { get; set; }

        public ApiResponseNew(bool success, string message, T data, object errors, int statusCode)
        {
            Success = success;
            Message = message;
            Data = data;
            Errors = errors;
            StatusCode = statusCode;
        }

        // Convenience static methods
        public static ApiResponseNew<T> SuccessResponse(T data, string message = "Success", int statusCode = 200)
        {
            return new ApiResponseNew<T>(true, message, data, null, statusCode);
        }

        public static ApiResponseNew<T> ErrorResponse(string message, object errors = null, int statusCode = 400)
        {
            return new ApiResponseNew<T>(false, message, default, errors, statusCode);
        }
    }

    public class HandlerResult<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string ErrorMessage { get; set; }

        public static HandlerResult<T> SuccessResult(T data) =>
            new HandlerResult<T> { Success = true, Data = data };

        public static HandlerResult<T> Failure(string errorMessage) =>
            new HandlerResult<T> { Success = false, ErrorMessage = errorMessage };
    }




}


