using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StationaryDtlHistory
{
    public long Uid { get; set; }

    public string? StationaryType { get; set; }

    public DateTime? IssueDate { get; set; }

    public long LrNumber { get; set; }

    public string? IssueTo { get; set; }

    public DateTime? UsedDate { get; set; }

    public long? Id { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? ModifiedData { get; set; }

    public string? ModifyBy { get; set; }

    public string? StationaryType1 { get; set; }
}
