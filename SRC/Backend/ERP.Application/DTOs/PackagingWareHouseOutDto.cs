namespace ERP.Application.DTOs
{
    public class PartOptionDto
    {
        public string TEXT { get; set; }
        public string VAL { get; set; }
    }

    public class StockCheckDto
    {
        public object availableQty { get; set; }
    }

    public class PackagingWareHouseOutSubmitRequest
    {
        public string FromCustomer { get; set; }
        public string ToCustomer { get; set; }
        public string ChallanNo { get; set; }
        public string OutDate { get; set; }
        public List<PartEntry> Parts { get; set; }
    }

    public class PartEntry
    {
        public string PartName { get; set; }
        public string FlowId { get; set; }
        public int Quantity { get; set; }
    }

    public class PackagingWareHouseOutSubmitResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}
