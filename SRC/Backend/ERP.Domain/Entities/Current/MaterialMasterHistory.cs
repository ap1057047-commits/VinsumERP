using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MaterialMasterHistory
{
    public int? Id { get; set; }

    public int? SerialNo { get; set; }

    public string? Code { get; set; }

    public string? Description { get; set; }

    public string? TaxApplicable { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModfiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
