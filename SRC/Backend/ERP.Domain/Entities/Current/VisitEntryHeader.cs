using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitEntryHeader
{
    public int Id { get; set; }

    public string? ReferencePerson { get; set; }

    public string? ReferenceNo { get; set; }

    public string? ReferenceEmail { get; set; }

    public string? Branch { get; set; }

    public string? Type { get; set; }

    public int? CreatedByName { get; set; }

    public string? CreatedByNo { get; set; }

    public string? CreatedByEmail { get; set; }

    public string OppCustomerName { get; set; } = null!;

    public string? OppContactPerson { get; set; }

    public string? OppContactNo { get; set; }

    public string? OppContactEmail { get; set; }

    public string OppBranch { get; set; } = null!;

    public int? FollowUpBy { get; set; }

    public string? FollowUpNo { get; set; }

    public string? FollowUpEmail { get; set; }

    public string ActiveStatus { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? ModifyBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public int? CustomerName { get; set; }

    public string? Feasibility { get; set; }

    public string? Status { get; set; }

    public string? Source { get; set; }
}
