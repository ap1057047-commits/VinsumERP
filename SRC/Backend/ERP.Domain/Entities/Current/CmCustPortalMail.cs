using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmCustPortalMail
{
    public int Srno { get; set; }

    public string? Type { get; set; }

    public string? ToId { get; set; }

    public string? CcId { get; set; }

    public string? BranchCode { get; set; }

    public int? CustomerCode { get; set; }

    public int? CorpCustCode { get; set; }

    public string? Isactive { get; set; }

    public string? FormUrl { get; set; }
}
