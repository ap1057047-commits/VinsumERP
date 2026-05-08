using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FeedbackCustomer
{
    public int Id { get; set; }

    public int CustomerCode { get; set; }

    public string CustomerName { get; set; } = null!;

    public string FeedbackMsg { get; set; } = null!;

    public int Rating { get; set; }

    public DateTime CreatedDate { get; set; }
}
