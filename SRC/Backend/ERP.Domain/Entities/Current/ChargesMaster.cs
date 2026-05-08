using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ChargesMaster
{
    public int ChargeId { get; set; }

    public string? ChargeDesc { get; set; }

    public string? ApplicableTo { get; set; }

    public string? Active { get; set; }

    public string? DebitAcCode { get; set; }

    public string? CreditAcCode { get; set; }

    public int? Rate { get; set; }

    public int? RangeFrom { get; set; }

    public int? RangeTo { get; set; }

    public int? MinCharge { get; set; }

    public int? LinkValue { get; set; }

    public int? LinkId { get; set; }

    public int? LinkType { get; set; }

    public DateOnly? EffectiveFrom { get; set; }

    public DateOnly? EffectiveTo { get; set; }

    public string? TaxAppicable { get; set; }

    public int? TaxDebate { get; set; }

    public string? Product { get; set; }
}
