using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtBrokerRequest
{
    public int Id { get; set; }

    public string Branch { get; set; } = null!;

    public string? BrokerName { get; set; }

    public string Address { get; set; } = null!;

    public string MobileNo { get; set; } = null!;

    public string? EmailId { get; set; }

    public string? Account { get; set; }

    public string? BankName { get; set; }

    public string? IfscCode { get; set; }

    public string? PanNo { get; set; }

    public string? PanName { get; set; }

    public string? ApprovalStatus { get; set; }

    public string? ApprovalBy { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? PanFilePath { get; set; }

    public string? ChequeFilePath { get; set; }

    public string? PanImageType { get; set; }

    public string? ChequeImageType { get; set; }

    public string? Remarks { get; set; }

    public int? BrokerCode { get; set; }

    public long? AadharNo { get; set; }
}
