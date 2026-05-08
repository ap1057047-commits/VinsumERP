using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitingCard
{
    public int CardId { get; set; }

    public string? Image1 { get; set; }

    public string? Image2 { get; set; }

    public string? Name { get; set; }

    public string? JobTitle { get; set; }

    public string? Organization { get; set; }

    public string? Mobile1 { get; set; }

    public string? Mobile2 { get; set; }

    public string? Telephone { get; set; }

    public string? Email { get; set; }

    public string? Fax { get; set; }

    public string? Website { get; set; }

    public string? ImageBarcode { get; set; }

    public string? Address { get; set; }

    public string? CreatedBy { get; set; }
}
