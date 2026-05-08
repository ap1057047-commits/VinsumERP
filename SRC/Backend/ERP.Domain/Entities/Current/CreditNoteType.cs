using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CreditNoteType
{
    public int Id { get; set; }

    public string? NoteType { get; set; }

    public string? Reason { get; set; }
}
