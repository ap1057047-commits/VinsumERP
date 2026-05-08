using System;

namespace ERP.Application.DTOs
{
    public class BillPrintTmMlkHeaderDto
    {
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string CustomerGSTIN { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerEmail { get; set; }

        public string VendorCode { get; set; }
        public string BranchAddress { get; set; }
        public string BranchGST { get; set; }
        public string BranchStateCode { get; set; }
        public string BranchStateNumber { get; set; }

        public string SAC { get; set; }

        public decimal BillAmount { get; set; }
        public decimal OriginBillAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }

        public decimal CGSTAmount { get; set; }
        public decimal SGSTAmount { get; set; }
        public decimal IGSTAmount { get; set; }

        public string CGSTPercent { get; set; }
        public string SGSTPercent { get; set; }
        public string IGSTPercent { get; set; }

        public string Location { get; set; }
        public string Department { get; set; }

        public string AmountInWords { get; set; }
        public string TaxPayable { get; set; }

        public string SESNumber { get; set; }
        public string ContactPerson { get; set; }
    }
}
