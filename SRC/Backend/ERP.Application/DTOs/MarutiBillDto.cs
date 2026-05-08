namespace ERP.Application.DTOs
{
    public class MarutiBillOption
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    public class MarutiBillSubmitRequest
    {
        public string BillNo { get; set; }
        public string InvNo { get; set; }
        public string ModifiedBy { get; set; }
    }

    public class MarutiBillSubmitResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
