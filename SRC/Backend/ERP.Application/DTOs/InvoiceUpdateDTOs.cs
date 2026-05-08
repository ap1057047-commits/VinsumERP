using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class UpdateInvoiceDetailRequest
    {
        public long DocketNumber {  get; set; } 

        public int UserId { get; set; }

        public List<InvoiceDetail> InvoiceDetails { get; set; }
    }

    public class InvoiceDetail
    {
        public string HiddenInvoiceNo { get; set; }
        public string InvoiceNo { get; set; }
        public string InvoiceDate { get; set; }
        public int InvoiceValue { get; set; }
        public string ConsignorPartNo { get; set; }
        public string ConsigneePartNo { get; set; }
        public int Quantity { get; set; }
        public string ItemSkuId { get; set; }
        public string PalletId { get; set; }
        public int PalletQty { get; set; }
        public string EwayBillNo { get; set; }
        public string EwayBillDate { get; set; }


    }
}
