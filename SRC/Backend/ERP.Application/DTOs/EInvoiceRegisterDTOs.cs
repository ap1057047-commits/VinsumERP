namespace ERP.Application.DTOs
{
    public class EInvoiceRegisterQueryDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public class EInvoiceRegisterDto
    {
        public string GroupInvNumber { get; set; }
        public string Branch { get; set; }
        public string InvoiceDate { get; set; }
        public string EInvoiceDate { get; set; }
        public string InvoiceType { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public decimal BillAmount { get; set; }
        public decimal Tax1 { get; set; }
        public decimal Tax2 { get; set; }
        public decimal Tax3 { get; set; }
        public decimal TotalAmount { get; set; }
        public string AckNo { get; set; }
        public string EInvoicePdf { get; set; }
        public string IRN { get; set; }
    }

    public class DownloadEInvoiceRequestDto
    {
        public string InvoiceNumber { get; set; }
        public string PdfUrl { get; set; }
    }
}