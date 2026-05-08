using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CareerPage
{
    public decimal Id { get; set; }

    public string? JobTitle { get; set; }

    public string? Location { get; set; }

    public string? SalaryRange { get; set; }

    public string? Type { get; set; }

    public string? TotalOpening { get; set; }

    public string? Description { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
