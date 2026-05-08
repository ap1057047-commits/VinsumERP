

using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2019.Excel.ThreadedComments;
using DocumentFormat.OpenXml.Wordprocessing;
using ERP.Domain.Entities.Current;
using MediatR;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ERP.Application.DTOs
{
    public class PackagingChallanRequest : IRequest<PackagingChallanResponse>
    {
        public int DocketNumber { get; set; }

        public string RequestType { get; set; }

    }

    public class PackagingChallanResponse
    {
        public string ChallanType { get; set; }
        public string CopyName { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public long ChallanNumber { get; set; }
        public string FromCity { get; set; }
        public string ToCity { get; set; }
        public string Consignor { get; set; }
        public string Consignee { get; set; }
        //public string ConsigneeNameSecond { get; set; }
        public string ConsignorAddress { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsignorGSTIN { get; set; }
        public string ConsigneeGSTIN { get; set; }
        public string VinsumNameAndAddress { get; set; }

        public string OtherTransporterName { get; set; }
        public string OtherLRNumber { get; set; }


        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public List<ItemDetails> ItemDetails { get; set; }

    }


    public class ItemDetails
    {
        public string RPEType { get; set; }
        public string RPEIDSize { get; set; }
        public int RPEQty { get; set; }
        public string Remarks { get; set; }
        public decimal? RATE { get; set; }
        public int? HSN_CODE { get; set; }
        public decimal? AMT { get; set; }
    }
}
