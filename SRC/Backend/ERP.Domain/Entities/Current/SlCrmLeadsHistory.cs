using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SlCrmLeadsHistory
{
    public long? Id { get; set; }

    public string? CompanyName { get; set; }

    public string? CompanyCode { get; set; }

    public string? CustomerName { get; set; }

    public long? CustomerPhone { get; set; }

    public string? CustomerEmail { get; set; }

    public string? CustomerAddress { get; set; }

    public string? Description { get; set; }

    public string? Branch { get; set; }

    public string? BranchPersonName { get; set; }

    public long? BranchCont { get; set; }

    public string? BranchEmail { get; set; }

    public string? BranchAddress { get; set; }

    public string? FollowUpPerson { get; set; }

    public long? FollowUpCont { get; set; }

    public string? FollowUpEmail { get; set; }

    public string? FollowUpAddress { get; set; }

    public string? Feasibility { get; set; }

    public string? ActiveStatus { get; set; }

    public string? LeadStatus { get; set; }

    public double? AnnualRevenue { get; set; }

    public string? LeadSource { get; set; }

    public string? Industry { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
