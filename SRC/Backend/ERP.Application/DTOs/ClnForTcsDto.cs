namespace ERP.Application.DTOs
{
    public class ClnForTcsSubmitRequest
    {
        public string ChallanNumbers { get; set; }
        public string Type { get; set; }
        public string CreatedBy { get; set; }
    }

    public class ClnForTcsSubmitResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
