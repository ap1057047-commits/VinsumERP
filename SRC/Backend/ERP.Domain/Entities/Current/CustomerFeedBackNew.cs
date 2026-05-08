using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerFeedBackNew
{
    public int Id { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? MobileNumber { get; set; }

    public string? Feedback { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CrpoCustCode { get; set; }

    public string? Email { get; set; }

    public string? Title { get; set; }
}
