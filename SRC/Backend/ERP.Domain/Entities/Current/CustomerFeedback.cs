using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerFeedback
{
    public int Id { get; set; }

    public string? CustomerName { get; set; }

    public decimal? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? Feedback { get; set; }

    public DateTime? CreatedOn { get; set; }
}
