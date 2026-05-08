using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmWebEnquiry
{
    public string? Name { get; set; }

    public string? ContactNo { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? EmailId { get; set; }

    public string? Message { get; set; }

    public string? Subject { get; set; }

    public string? MailSend { get; set; }

    public int Id { get; set; }
}
