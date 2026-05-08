using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class FormanMasterCommands : IRequest<CommonResponse>
    {
        public long IpFormantId { get; set; }
        public string FormanName { get; set; }
        public string FormanFatherName { get; set; }
        public string FormanDob { get; set; }
        public string MobileNumber { get; set; }
        public string FormanPanName { get; set; }
        public string PanNumber { get; set; }
        public string CardLastFourDigits { get; set; }
        public string AadharNumber { get; set; }
        public string AccountNumber { get; set; }
        public string IfscCode { get; set; }
        public string BankName { get; set; }
        public string FormanAddress { get; set; }
        public bool IpIsActive { get; set; }
        public string DriverLicenseNumber { get; set; }
        public string DriverLicenseIssueDate { get; set; }
        public string DriverLicenseValidUpto { get; set; }
        public string IssueAuthority { get; set; }
        public string FileUpload { get; set; }
        public string LoginUser { get; set; }
    }
}
