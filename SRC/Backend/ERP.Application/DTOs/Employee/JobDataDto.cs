using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class JobDataDto
    {
        public string? BRANCH_CODE { get; set; }
        public string? CAT_CODE { get; set; }
        public string? DEPT_CODE { get; set; }
        public string? JOB_FUNCTION_ID { get; set; }
        public string? ROLE_ID { get; set; }
        public string? SHIFT_ID { get; set; }
    }
}
