using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class EmpDocDataDto
    {
        public string? DOC_ID { get; set; }
        public string? DOC_FILE_PATH { get; set; }
        public string? DOC_FILE { get; set; }
        public string? DOC_NAME { get; set; }
        public string? MANDATORY { get; set; }
    }
}
