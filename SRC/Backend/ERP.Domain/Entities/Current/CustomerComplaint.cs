using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerComplaint
{
    public int ComplainNo { get; set; }

    public string? CustomerCode { get; set; }

    public string? EmailId { get; set; }

    public decimal? MobileNo { get; set; }

    public string? ComplaintType { get; set; }

    public string? Address { get; set; }

    public string? OthersDesc { get; set; }

    public string? DocketDetails { get; set; }

    public string? ConcernDesc { get; set; }

    public DateTime? ComplainDate { get; set; }

    public string? Branch { get; set; }

    public string? CustomerName { get; set; }

    public string EntryBy { get; set; } = null!;

    public string? CompStatus { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Remarks { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
