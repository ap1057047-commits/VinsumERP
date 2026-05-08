using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerAdviceRemarksHistory
{
    public int? CustomerCode { get; set; }

    public decimal? AdviceAmt { get; set; }

    public string? OutstandingRemarks { get; set; }

    public string? CollectionRemarks { get; set; }

    public string? UnsubmittedRemarks { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? BranchCode { get; set; }

    public DateTime? CreditDate { get; set; }
}
