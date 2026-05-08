using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MaterialMaster
{
    public int Id { get; set; }

    public int SerialNo { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string TaxApplicable { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModfiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
