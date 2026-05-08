using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FeedBackDetail
{
    public int? FeedBackNo { get; set; }

    public int? Emplid { get; set; }

    public int? FeedBackSrno { get; set; }

    public int? Rating { get; set; }

    public int? TaskId { get; set; }
}
