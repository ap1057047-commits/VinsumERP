using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerBookingCompare6Month
{
    public int CustomerCode { get; set; }

    public int? CorpCustCode { get; set; }

    public decimal? PrevAmt { get; set; }

    public decimal? CurrAmt { get; set; }
}
