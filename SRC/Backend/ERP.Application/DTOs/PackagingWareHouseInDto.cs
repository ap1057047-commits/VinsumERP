namespace ERP.Application.DTOs
{
    public class PackagingWareHouseInGRNEntry
    {
        public string RequestNo { get; set; }
        public string GrnNumber { get; set; }
        public string GrnDate { get; set; }
    }

    public class PackagingWareHouseInSubmitResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
