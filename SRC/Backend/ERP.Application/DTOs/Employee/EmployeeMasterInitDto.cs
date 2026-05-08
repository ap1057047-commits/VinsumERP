using System.Collections.Generic;

namespace ERP.Application.DTOs.Employee
{
    public class EmployeeMasterInitDto
    {
        public List<DropDownDto> BusinessUnits { get; set; }
        public List<QualificationDto> Qualifications { get; set; }
        public List<ExperienceDto> Experiences { get; set; }
        public List<FamilyDto> Families { get; set; }

        public List<ComponentDto> Earnings { get; set; }
        public List<ComponentDto> Deductions { get; set; }

        public List<DocumentDto> Documents { get; set; }

        public List<DropDownDto> Branches { get; set; }
        public List<DropDownDto> Categories { get; set; }
        public List<DropDownDto> Departments { get; set; }
        public List<DropDownDto> Shifts { get; set; }

        public List<DropDownDto> Supervisors { get; set; }
        public List<DropDownDto> Managers { get; set; }
        public List<DropDownDto> ReferenceEmployees { get; set; }

        public List<DropDownDto> States { get; set; }
    }
}
