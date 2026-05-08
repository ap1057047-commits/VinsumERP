using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DepsEntryComment
{
    public int Id { get; set; }

    public int? Dwbno { get; set; }

    public string? DwbComment { get; set; }

    public string? CommentedBy { get; set; }

    public DateTime? CommentedOn { get; set; }

    public string? Status { get; set; }
}
