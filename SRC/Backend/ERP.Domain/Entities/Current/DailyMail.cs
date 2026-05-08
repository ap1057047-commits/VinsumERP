using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DailyMail
{
    public string? MailReceiver { get; set; }

    public string? MailSubject { get; set; }

    public string? MailMassage { get; set; }

    public string? AttachmentName { get; set; }

    public string? Query { get; set; }

    public DateOnly? LastSendDate { get; set; }

    public string? MailCatg { get; set; }

    public int ReportId { get; set; }

    public string? Cc { get; set; }
}
