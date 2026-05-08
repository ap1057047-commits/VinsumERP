using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KraListMaster
{
    public int Id { get; set; }

    public int SrNo { get; set; }

    public string KraDescription { get; set; } = null!;

    public string? KraXlxsFormatPath { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Isactive { get; set; }
}
