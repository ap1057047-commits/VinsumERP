namespace ERP.Application.DTOs
{
    public class GenerateEInvoiceRequestDto
    {
        public List<long> GroupInvoiceNumber { get; set; } = new();
    }

    public class GenerateEInvoiceResponseDto
    {
        public List<GenerateEInvoiceResponseItemDto>? PayLoad { get; set; }
    }

    public class GenerateEInvoiceResponseItemDto
    {
        public long GroupInvoiceNumber { get; set; }
        public bool EInvoiceStatus { get; set; }
    }
}
