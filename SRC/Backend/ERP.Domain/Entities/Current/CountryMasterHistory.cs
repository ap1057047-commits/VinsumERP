using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CountryMasterHistory
{
    public int? Id { get; set; }

    public int? SerialNo { get; set; }

    public string? CountryCode { get; set; }

    public string? CountryName { get; set; }

    public string? Continent { get; set; }

    public string? Capital { get; set; }

    public string Currency { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
