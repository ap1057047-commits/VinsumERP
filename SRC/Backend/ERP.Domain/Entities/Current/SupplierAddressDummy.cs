using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SupplierAddressDummy
{
    public string? VendorCode { get; set; }

    public string? SupplierName { get; set; }

    public string? SupplierAddress { get; set; }

    public string? City { get; set; }

    public int? PostalCode { get; set; }

    public string? Region { get; set; }

    public string? TaxNumber3 { get; set; }
}
