using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TafeDeliveryRequest
{
    public string Drid { get; set; } = null!;

    public string? DeliveryRequestNum { get; set; }

    public string? Lrnumber { get; set; }

    public string? Drroute { get; set; }

    public string? ShippingPoint { get; set; }

    public string? ReceivingPoint { get; set; }

    public string? InvoiceRefId { get; set; }

    public string? InvoiceNum { get; set; }

    public string? InvoiceDate { get; set; }

    public string? InvoiceValue { get; set; }

    public string? VendorCode { get; set; }

    public string? VendorName { get; set; }

    public string? VendorCity { get; set; }

    public string? VendorPincode { get; set; }

    public string? PartNumber { get; set; }

    public string? PartDescription { get; set; }

    public string? WeightUom { get; set; }

    public string? NetWeight { get; set; }

    public string? GrossWeight { get; set; }

    public string? Length { get; set; }

    public string? Width { get; set; }

    public string? Height { get; set; }

    public string? PackageType { get; set; }

    public string? InvoiceQty { get; set; }

    public string? InvoiceConfirmationDate { get; set; }

    public string? TransporterCode { get; set; }

    public string? TransporterName { get; set; }

    public DateTime? AudDate { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? UpdDate { get; set; }

    public string? UpdUser { get; set; }
}
