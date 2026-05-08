using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SmsMonthlyVisitPlan
{
    public int Id { get; set; }

    public string? AgendaType { get; set; }

    public DateTime? PlanDate { get; set; }

    public DateTime? ActualVisitDate { get; set; }

    public string? CustomerName { get; set; }

    public string? Address { get; set; }

    public string? PlanStatus { get; set; }

    public string? CustomerType { get; set; }

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public string? Agenda { get; set; }

    public string? Outcome { get; set; }

    public string? CurrentStatus { get; set; }

    public string? RfqRecd { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ContactPerson1Name { get; set; }

    public long? ContactPerson1Number { get; set; }

    public string? ContactPerson2Name { get; set; }

    public long? ContactPerson2Number { get; set; }

    public string? ContactPerson3Name { get; set; }

    public long? ContactPerson3Number { get; set; }

    public string? CustomerCode { get; set; }

    public string? LandlineNumber { get; set; }
}
