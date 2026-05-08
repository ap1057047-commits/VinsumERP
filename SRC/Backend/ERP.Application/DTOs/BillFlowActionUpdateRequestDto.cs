using System.Collections.Generic;

namespace ERP.Application.DTOs
{
    public class BillFlowActionUpdateRequestDto
    {
        public string UpdatedBy { get; set; }
        public List<BillFlowActionUpdateItemDto> Items { get; set; }
    }
}
