using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ExpressproductdetailsVk
{
    public int Id { get; set; }

    public string? Product { get; set; }

    public string? ServiceType { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }
}
