using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqOptionsHistory
{
    public string? RfqNo { get; set; }

    public DateOnly? RfqDate { get; set; }

    public string? CustomerName { get; set; }

    public string? PackagingType { get; set; }

    public string? ProductType { get; set; }

    public string? ProductDimension { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? RowId { get; set; }
}
