using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerComplaint1
{
    public int ComplaintId { get; set; }

    public string? CustomerName { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? ReferenceType { get; set; }

    public string? ReferenceNo { get; set; }

    public string? ComplaintType { get; set; }

    public string? ContactMethod { get; set; }

    public string? Description { get; set; }

    public string? LoadType { get; set; }

    public string? FromCity { get; set; }

    public string? ToCity { get; set; }

    public string? Material { get; set; }

    public string? PackType { get; set; }

    public decimal? WeightKg { get; set; }

    public string? FilePath { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ComplaintStatus { get; set; }

    public string? UpdateRemark { get; set; }

    public string? ModifyBy { get; set; }

    public DateOnly? ModifyDate { get; set; }
}
