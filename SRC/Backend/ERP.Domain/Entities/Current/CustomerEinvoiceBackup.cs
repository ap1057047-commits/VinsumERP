using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerEinvoiceBackup
{
    public int CustomerCode { get; set; }

    public int? CorpCustCode { get; set; }

    public string? LegalName { get; set; }

    public string? TradeName { get; set; }

    public string? Address { get; set; }

    public string? Gstin { get; set; }

    public string? BranchName { get; set; }

    public string? St { get; set; }

    public string? Location { get; set; }

    public string? Bno { get; set; }

    public string? StateCode { get; set; }

    public string? Distric { get; set; }

    public string? City { get; set; }

    public string? Flno { get; set; }

    public string? Lt { get; set; }

    public decimal? Pincode { get; set; }

    public string? Lg { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? Dty { get; set; }
}
