namespace ERP.Application.DTOs
{
    public class PackagingIssueReceiveSubmitRequest
    {
        public string Dwbno { get; set; }
        public string ReceivedBy { get; set; }
    }

    public class PackagingIssueReceiveSubmitResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
