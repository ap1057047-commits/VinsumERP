using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class CreateEmployeeRequestDto
    {
        public int DivCode { get; set; }
        public int BusinessUnit { get; set; }
        public string? EmployeeType { get; set; }   // drpEmplCat
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime Dob { get; set; }
        public DateTime Doj { get; set; }
        public string Gender { get; set; }
        public string ActiveStatus { get; set; }
        public string? MaritalStatus { get; set; }
        public DateTime? Anniversary { get; set; }

        public string? PersonalEmail { get; set; }
        public string? OfficeEmail { get; set; }
        public string? PersonalMobile { get; set; }
        public string? OfficialMobile { get; set; }

        public string? BloodGroup { get; set; }
        public string? Religion { get; set; }
        public string PanNo { get; set; }
        public string AadharNo { get; set; }
        public string? PassportNo { get; set; }

        public string? SupervisorId { get; set; }
        public string? ManagerId { get; set; }
        public string? BranchCode { get; set; }
        public string? Department { get; set; }
        public string? Category { get; set; }
        public string? Shift { get; set; }

        public string? MobilePunch { get; set; } // Maps to ROAMING_PUNCH
        public string? FacePunch { get; set; }

        // ✅ New Fields added for Full Data Coverage
        public string? PfApplicable { get; set; }
        public string? UanNo { get; set; }
        public string? EsiApplicable { get; set; }
        public string? EsiNo { get; set; }
        public string? InsuranceNo { get; set; }
        public DateTime? ConfirmationDate { get; set; }
        public DateTime? ResignDate { get; set; }

        public string? CreatedBy { get; set; } // Session["User"]
        public string? QualificationsJson { get; set; }


        [JsonIgnore]
        public List<EmployeeQualificationDto> Qualifications { get; set; } = new();


        // ✅ MOVE FILE HERE
        public IFormFile? ProfileFile { get; set; }
    }

}
