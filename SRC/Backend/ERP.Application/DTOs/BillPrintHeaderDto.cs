namespace ERP.Application.DTOs
{
    public class BillPrintHeaderDto
    {
        public string billno { get; set; }
        public string BRANCH { get; set; }
        public string INVOICEDATE { get; set; }
        public string CUSTOMERCODE { get; set; }
        public string CUSTOMERNAME { get; set; }
        public int BILLAMOUNT { get; set; }
        public int TOTALAMOUNT { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public decimal stax { get; set; }
        public decimal kktax { get; set; }
        public decimal sbtax { get; set; }
        public string GROUPINVNUMBER { get; set; }
    }
}
