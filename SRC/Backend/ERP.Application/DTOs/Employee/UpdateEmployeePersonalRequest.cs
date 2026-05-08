using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeePersonalRequest
    {
        public string EmplId { get; set; }
        public string DivCode { get; set; }

        public string? AadharNo { get; set; }
        public string? BloodGroup { get; set; }
        public string? BusinessUnit { get; set; }
        public string? EmployeeType { get; set; }
        public string? Gender { get; set; }
        public string? HrStatus { get; set; }
        public string? PayrollStatus { get; set; }
        public string? HrReason { get; set; }
        public string? ManagerId { get; set; }
        public string? SupervisorId { get; set; }
        public string? MaritalStatus { get; set; }
        public string? Religion { get; set; }

        public string? OfficeEmail { get; set; }
        public string? PersonalEmail { get; set; }
        public string? OfficialMobile { get; set; }
        public string? PersonalMobile { get; set; }

        public string? PanNo { get; set; }
        public string? PassportNo { get; set; }
        public string? InsuranceNo { get; set; }
        public string? UanNo { get; set; }

        public string? PfApplicable { get; set; }
        public string? EsiApplicable { get; set; }
        public string? EsiNo { get; set; }

        public string? MobilePunchFlag { get; set; }
        public string? FacePunch { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public DateTime? Anniversary { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? ResignDate { get; set; }

        public IFormFile? ProfileImage { get; set; }
    }

}
