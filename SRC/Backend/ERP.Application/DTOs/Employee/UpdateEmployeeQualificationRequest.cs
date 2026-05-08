using Microsoft.AspNetCore.Http;
using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeQualificationRequest
    {
        public string? EmplId { get; set; }
        public string? DivCode { get; set; }
        public string? UpdatedBy { get; set; }
        public List<QualificationDto> Qualifications { get; set; }
    }

 
}
