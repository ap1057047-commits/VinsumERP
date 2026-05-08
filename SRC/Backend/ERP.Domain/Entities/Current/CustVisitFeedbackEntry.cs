using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustVisitFeedbackEntry
{
    public int Id { get; set; }

    public string? Branch { get; set; }

    public int? CustomerCode { get; set; }

    public string? Address { get; set; }

    public long? MobileNo { get; set; }

    public DateOnly? VisitDate { get; set; }

    public string? VisitRemark { get; set; }

    public string? VisitedBy { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
