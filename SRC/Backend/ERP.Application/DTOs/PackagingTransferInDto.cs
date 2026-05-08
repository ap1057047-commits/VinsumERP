namespace ERP.Application.DTOs
{
    public class PackagingTransferInGRNEntry
    {
        public string Uid { get; set; }
        public string RequestNo { get; set; }
        public string GrnNumber { get; set; }
        public string GrnDate { get; set; }
    }

    public class PackagingTransferInSubmitResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
