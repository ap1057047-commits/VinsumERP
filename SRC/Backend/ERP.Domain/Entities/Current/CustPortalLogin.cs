using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustPortalLogin
{
    public string? LoginId { get; set; }

    public string? Pwd { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? Valid { get; set; }

    public string? MobImei { get; set; }

    public int? CorpCustCode { get; set; }

    public string? CustName { get; set; }

    public string? BranchCode { get; set; }
}
