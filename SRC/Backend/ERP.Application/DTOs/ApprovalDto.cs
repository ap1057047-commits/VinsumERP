namespace ERP.Application.DTOs
{
    public class ApprovalReportRequest
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class ApprovalActionRequest
    {
        public string AppNo { get; set; }
        public string ModifiedBy { get; set; }
    }
}
