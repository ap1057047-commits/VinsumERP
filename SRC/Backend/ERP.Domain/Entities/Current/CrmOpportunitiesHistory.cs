using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmOpportunitiesHistory
{
    public int? Id { get; set; }

    public string? OpportunityName { get; set; }

    public string? AccountName { get; set; }

    public DateTime? CloseDate { get; set; }

    public decimal? Amount { get; set; }

    public string? Description { get; set; }

    public string? Stage { get; set; }

    public double? Probability { get; set; }

    public string? ForecastCategory { get; set; }

    public string? NextStep { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
