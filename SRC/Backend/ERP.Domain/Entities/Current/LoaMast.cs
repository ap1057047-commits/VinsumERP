using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LoaMast
{
    public string? LoaCode { get; set; }

    public string? LoaType { get; set; }

    public string? LoaDesc { get; set; }

    public string? LoaTransactionType { get; set; }

    public string? LoaAccountCode { get; set; }

    public string? SuggestedNarration { get; set; }

    public string? DocType { get; set; }

    public string? Flag { get; set; }
}
