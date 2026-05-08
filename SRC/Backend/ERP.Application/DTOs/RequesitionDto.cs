
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class RequesitionDto
    {
        public decimal RequisitionID { get; set; }
        public string? ReferenceNumber { get; set; }

        public string Department { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;

        public int Vacancies { get; set; }
        public string ExperienceRequired { get; set; } = string.Empty;

        public decimal? SalaryRangeMin { get; set; }
        public decimal? SalaryRangeMax { get; set; }

        public string? RequiredSkills { get; set; }
        public string JobDescription { get; set; } = string.Empty;

        public string Status { get; set; } = "DRAFT";

        public decimal CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
      
        public string? Location { get; set; }
        public string? JobType { get; set; }

    }
}



