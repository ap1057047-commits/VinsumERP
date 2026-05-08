namespace ERP.Application.DTOs
{
    public class ApproveRequest
    {
        public string RequestNo { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class ApproveResponse
    {
        public bool success { get; set; }
    }

    public class BranchPaymentExportResponse
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
    }
}
