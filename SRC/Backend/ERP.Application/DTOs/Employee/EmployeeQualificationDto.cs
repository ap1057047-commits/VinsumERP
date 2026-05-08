using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class EmployeeQualificationDto
    {
        public int DegreeId { get; set; }
        public int BoardId { get; set; }
        public string? PassedYear { get; set; }
        public string? Rank { get; set; }
        public string? Marks { get; set; }
    }

}
