using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TollTransDtl
{
    public string? TransDateTime { get; set; }

    public DateOnly? ProcessDate { get; set; }

    public string? RegisNo { get; set; }

    public string? TollActivity { get; set; }

    public string? TollPlazaCode { get; set; }

    public string? TollTransDescription { get; set; }

    public string? TransRefNo { get; set; }

    public string? TollUniqId { get; set; }

    public decimal? CrAmnt { get; set; }

    public decimal? DrAmnt { get; set; }

    public string? TcsFlg { get; set; }

    public string? TcsBranch { get; set; }

    public string? TcsNo { get; set; }

    public DateOnly? TcsDate { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }
}
