using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsStockRecord
{
    public decimal Id { get; set; }

    public string? PlantCode { get; set; }

    public string? BranchCode { get; set; }

    public string? ProductItem { get; set; }

    public int? Quality { get; set; }

    public string? BarcodeNo { get; set; }

    public string? Remarks { get; set; }

    public int? Status { get; set; }

    public string? TransitStatus { get; set; }

    public string? CustomerCode { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
