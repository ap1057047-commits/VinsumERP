using System.Collections.Generic;

namespace ERP.Application.DTOs
{
    public class SearchChallanResponseDto
    {
        public ChallanHeaderDto Header { get; set; }
        public List<ChallanLineDto> Lines { get; set; }
        public List<EmployeeDropdownDto> Employees { get; set; }
        public bool IsFleetKmRequired { get; set; }
        public bool IsFleetOwn { get; set; }
        public string ValidationMessage { get; set; }
    }
}
