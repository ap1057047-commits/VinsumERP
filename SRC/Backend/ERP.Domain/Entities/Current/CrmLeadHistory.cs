using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmLeadHistory
{
    public long Id { get; set; }

    public string Salutation { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string? Title { get; set; }

    public string? Website { get; set; }

    public string? Description { get; set; }

    public string LeadStatus { get; set; } = null!;

    public long? Phone { get; set; }

    public string Email { get; set; } = null!;

    public string? City { get; set; }

    public long? PostalCode { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public int? Employees { get; set; }

    public double? AnnualRevenue { get; set; }

    public string? LeadSource { get; set; }

    public string? Industry { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
