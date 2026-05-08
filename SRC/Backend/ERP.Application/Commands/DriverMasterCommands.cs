using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class FetchAndInsertDLCommand : IRequest<LicenseFetchResponse>
    {
        public string? DLNo { get; set; }
        public string? Dob { get; set; }
    }

    public class CreateDriverCommand : IRequest<DriverCreateResponse>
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
        public string? BranchCode { get; set; }
        public string? UserCode { get; set; }
    }

    public class UpdateDriverCommand : IRequest<DriverUpdateResponse>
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
    }
}
