using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BrokerMaster
{
    public string? BrokerName { get; set; }

    public string Address { get; set; } = null!;

    public string? ContNo { get; set; }

    public string MobileNo { get; set; } = null!;

    public string? EmailId { get; set; }

    public string? Account { get; set; }

    public string? BankName { get; set; }

    public string? IfscCode { get; set; }

    public string? PanNo { get; set; }

    public string? PanName { get; set; }

    public string Branch { get; set; } = null!;

    public int BrokerCode { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public long? AadharNo { get; set; }
}
