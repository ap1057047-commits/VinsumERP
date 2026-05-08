namespace ERP.Application.DTOs
{
    public class DocketDetailsRequest
    {
        public int DocketNumber { get; set; }
        public string LoginBranch { get; set; }
    }

    public class DocketDetailsForInvUpdateResponse
    {
        public long  DwbNo { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public string EwayBillNumber { get; set; }
        public string EwayBillDate { get; set; }
        public int  Value { get; set; }
        public string ConsignorPartNo { get; set; }
        public string ConsigneePartNo { get; set; }
        public string ItemSkuID { get; set; }
        public int ItemQty { get; set; }
        public string PalletID { get; set; }
        public int PalletQty { get; set; }
    }

}
