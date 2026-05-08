using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands
{
    public class SaveDocketCommand : IRequest<SaveDocketResponse>
    {
        // Header Fields (From page controls)
        public string LrType { get; set; }
        public string DocketNo { get; set; }
        public string BookingBranchCode { get; set; }
        public string BookingDate { get; set; }
        public string BillingCustomerCode { get; set; }
        public string ServiceModeCode { get; set; }
        public string ServiceTypeCode { get; set; }
        public string DeliveryBranchCode { get; set; }
        public string PaymentBasisCode { get; set; }
        public string PaymentByParty { get; set; }
        public string TotalPackages { get; set; }
        public string TotalActualWeight { get; set; }
        public string TotalChargeWeight { get; set; }
        public string DeliveryType { get; set; }
        public string PackingCode { get; set; }
        public string TransportationMode { get; set; }
        public string TotalDeclaredValue { get; set; }

        // Customer and Location Details
        public string ConsignorCode { get; set; }
        public string ConsigneeCode { get; set; }
        public string PinCode { get; set; }
        public string DeliveryArea { get; set; }
        public string ODAStatus { get; set; }

        // Other Details
        public string IndentNo { get; set; }
        public string ReferenceNo { get; set; }
        public decimal CodAmount { get; set; }
        public string Remarks { get; set; }
        public string UserId { get; set; }

        // Grid Data
        public List<InvoiceDetailDto> InvoiceDetails { get; set; } = new List<InvoiceDetailDto>();
        public List<CftDetailDto> CftDetails { get; set; } = new List<CftDetailDto>();
        public List<PackagingDetailDto> PackagingDetails { get; set; } = new List<PackagingDetailDto>();
        public List<ProductDetailDto> ProductDetails { get; set; } = new List<ProductDetailDto>();
    }
}
