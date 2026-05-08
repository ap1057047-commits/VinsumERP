using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CityMaster
{
    public int Id { get; set; }

    public int SerialNo { get; set; }

    public string CityCode { get; set; } = null!;

    public string CityName { get; set; } = null!;

    public decimal PinCode { get; set; }

    public string? Stdcode { get; set; }

    public string? Category { get; set; }

    public string? Zone { get; set; }

    public string StateCode { get; set; } = null!;

    public string CountryCode { get; set; } = null!;

    public string? DomInt { get; set; }

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CompanyId { get; set; }
}
