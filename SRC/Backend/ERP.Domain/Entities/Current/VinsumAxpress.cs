using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VinsumAxpress
{
    public int Id { get; set; }

    public string? CompanyName { get; set; }

    public long? ContactNo { get; set; }

    public string? Address { get; set; }

    public string? EmailId { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
