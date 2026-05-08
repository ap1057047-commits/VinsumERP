namespace ERP.Application.DTOs;

public class CCPTaxInvoiceLineItemDto
{
    public string CnNo { get; set; } = string.Empty;
    public string CnDate { get; set; } = string.Empty;
    public string Consignor { get; set; } = string.Empty;
    public string InvoiceNo { get; set; } = string.Empty;
    public string PartNo { get; set; } = string.Empty;
    public int ItemQty { get; set; }
    public decimal CbmPerPart { get; set; }
    public int Box { get; set; }
    public decimal ChargeableCbm { get; set; }
    public string GrnNo { get; set; } = string.Empty;
    public decimal Detention { get; set; }
    public decimal Rate { get; set; }
    public decimal TotalFreightValue { get; set; }
}

public class CCPTaxInvoiceDto
{
    public string InvoiceNo { get; set; } = string.Empty;
    public string Branch { get; set; } = string.Empty;
    public string BillDate { get; set; } = string.Empty;
    public string VendorCode { get; set; } = string.Empty;
    public string FromGstNo { get; set; } = string.Empty;
    public string ToGstNo { get; set; } = string.Empty;
    public string SacCode { get; set; } = string.Empty;
    public string PlaceOfSupply { get; set; } = string.Empty;
    public string PartyName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmailId { get; set; } = string.Empty;
    public string PanNo { get; set; } = string.Empty;
    public string PoNumber { get; set; } = string.Empty;
    public decimal Discount { get; set; }
    public decimal Igst { get; set; }
    public decimal TotalAmount { get; set; }
    public string AckNumber { get; set; } = string.Empty;
    public string AckDate { get; set; } = string.Empty;
    public string Irn { get; set; } = string.Empty;
    public List<CCPTaxInvoiceLineItemDto> LineItems { get; set; } = new List<CCPTaxInvoiceLineItemDto>();
}

