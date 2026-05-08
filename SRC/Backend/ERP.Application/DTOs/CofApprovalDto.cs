namespace ERP.Application.DTOs
{
    public class CofApprovalEntryResponse
    {
        public Dictionary<string, object>? Header { get; set; }
        public List<Dictionary<string, object>>? Lines { get; set; }
    }

    public class CofApprovalRequest
    {
        public string? CofNo { get; set; }
        public string? UserCode { get; set; }
    }

    public class CofApprovalResponse
    {
        public bool Approved { get; set; }
    }

    public class CofRejectResponse
    {
        public bool Rejected { get; set; }
    }
}
