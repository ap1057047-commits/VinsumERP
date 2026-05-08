using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MstPkgCustomerTemp
{
    public string? Branch { get; set; }

    public string? CustomerName { get; set; }

    public int? CustomerCode { get; set; }

    public string? PanNumber { get; set; }

    public string? GstNo { get; set; }

    public string? Address { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Isactive { get; set; }

    public string? BillingType { get; set; }
}
