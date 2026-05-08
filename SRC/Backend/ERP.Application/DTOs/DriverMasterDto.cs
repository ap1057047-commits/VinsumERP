namespace ERP.Application.DTOs
{
    public class VehicleOption
    {
        public string? Value { get; set; }
        public string? Label { get; set; }
    }

    public class ForemanOption
    {
        public string? Value { get; set; }
        public string? Label { get; set; }
    }

    public class DriverMasterDto
    {
        public string? DL_No { get; set; }
        public string? DL_Issue_Date { get; set; }
        public string? DL_Valid_Upto { get; set; }
        public string? Driver_Name { get; set; }
        public string? Father_Name { get; set; }
        public string? Mobile_No { get; set; }
        public string? Card_no { get; set; }
        public string? Aadhar { get; set; }
        public string? Vehicle_no { get; set; }
        public string? Address { get; set; }
        public string? Issue_Authority { get; set; }
        public string? Foreman_id { get; set; }
        public string? Black_Listed { get; set; }
        public string? Driver_Status { get; set; }
        public string? DL_Doc_File { get; set; }
    }

    public class DriverCreateResponse
    {
        public bool Success { get; set; }
        public int DriverId { get; set; }
    }

    public class DriverUpdateResponse
    {
        public bool Success { get; set; }
    }

    public class LicenseFetchRequest
    {
        public string? DLNo { get; set; }
        public string? Dob { get; set; }
    }

    public class LicenseFetchResponse
    {
        public string? ResponseData { get; set; }
    }
}
