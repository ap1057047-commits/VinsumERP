using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DeliveryRequest
{
    public int Id { get; set; }

    public string? RequestType { get; set; }

    public string? FromCustomerName { get; set; }

    public string? ToCustomerBranch { get; set; }

    public string? ToCustomer { get; set; }

    public string? ToCustomerLocation { get; set; }

    public string? PartName { get; set; }

    public string? PartNumber { get; set; }

    public string? LrNumber { get; set; }

    public string? InvoiceNumber { get; set; }

    public int? DeliveryQuantity { get; set; }

    public string? Remarks { get; set; }

    public string? CustCode { get; set; }

    public DateTime? CreateDate { get; set; }
}
