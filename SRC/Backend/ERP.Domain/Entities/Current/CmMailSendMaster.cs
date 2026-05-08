using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmMailSendMaster
{
    public int? Srno { get; set; }

    public string? SmtpServer { get; set; }

    public int? SmtpPort { get; set; }

    public string? SenderEmail { get; set; }

    public string? SenderUsername { get; set; }

    public string? SenderPassword { get; set; }

    public string? SenderDisplayName { get; set; }

    public string? ActiveStatus { get; set; }

    public string? AppPassword { get; set; }

    public string? ReceiverEmail { get; set; }
}
