using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitEntryMasterBackupAnkitSir03jul2021
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = null!;

    public string? ReferencePerson { get; set; }

    public string? ReferenceNo { get; set; }

    public string? ReferenceEmail { get; set; }

    public string Branch { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string? ActiveStatus { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CustomerCode { get; set; }

    public string? CorpCustomerCode { get; set; }
}
