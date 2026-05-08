namespace ERP.Application.DTOs
{
    public class TransferoutDetailCommandDto
    {
        public string PartName { get; set; } = string.Empty;

        public string FlowId { get; set; } = string.Empty;

        public int Quantity { get; set; }
    }
}