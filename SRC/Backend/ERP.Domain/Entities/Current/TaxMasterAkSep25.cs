using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TaxMasterAkSep25
{
    public string? Tax1Desc { get; set; }

    public decimal? Tax1Per { get; set; }

    public string? Tax1ColumnName { get; set; }

    public string? Tax1AccountCode { get; set; }

    public string? Tax2Desc { get; set; }

    public decimal? Tax2Per { get; set; }

    public string? Tax2ColumnName { get; set; }

    public string? Tax2AccountCode { get; set; }

    public string? Tax3Desc { get; set; }

    public decimal? Tax3Per { get; set; }

    public string? Tax3ColumnName { get; set; }

    public string? Tax3AccountCode { get; set; }

    public string? Tax4Desc { get; set; }

    public decimal? Tax4Per { get; set; }

    public string? Tax4ColumnName { get; set; }

    public string? Tax4AccountCode { get; set; }

    public string? Tax5Desc { get; set; }

    public decimal? Tax5Per { get; set; }

    public string? Tax5ColumnName { get; set; }

    public string? Tax5AccountCode { get; set; }

    public string? Tax6Desc { get; set; }

    public decimal? Tax6Per { get; set; }

    public string? Tax6ColumnName { get; set; }

    public string? Tax6AccountCode { get; set; }

    public DateOnly? EffectFromDate { get; set; }

    public DateOnly? EffectToDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Sac { get; set; }

    public string? Status { get; set; }

    public int TaxId { get; set; }
}
