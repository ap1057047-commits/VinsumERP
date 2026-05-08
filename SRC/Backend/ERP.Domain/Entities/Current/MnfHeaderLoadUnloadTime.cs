using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MnfHeaderLoadUnloadTime
{
    public int Id { get; set; }

    public int? MnfHdrId { get; set; }

    public string ManifestType { get; set; } = null!;

    public DateTime ManifestDate { get; set; }

    public long ManifestPcs { get; set; }

    public decimal ManifestWeight { get; set; }

    public string AckInd { get; set; } = null!;

    public string? LorryId { get; set; }

    public int? RefNo { get; set; }

    public DateTime? LoadStartTime { get; set; }

    public DateTime? LoadEndTime { get; set; }

    public DateTime? UnloadStartTime { get; set; }

    public DateTime? UnloadEndTime { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
