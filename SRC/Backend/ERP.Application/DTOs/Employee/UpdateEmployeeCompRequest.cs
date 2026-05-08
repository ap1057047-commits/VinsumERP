using System;
using System.Collections.Generic;

namespace ERP.Application.DTOs.Employee
{
    public class UpdateEmployeeCompRequest
    {
        public string EmplId { get; set; } = string.Empty;
        public string DivCode { get; set; } = string.Empty;
        public List<CompComponentDto> Components { get; set; } = new();
        public string? UpdatedBy { get; set; }
    }

    public class CompComponentDto
    {
        public string PinNum { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Valid { get; set; } = "VL";
        public string? Variable { get; set; }
    }
}
