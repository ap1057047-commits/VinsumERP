using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ProfileShare
{
    public string? FromEmailid { get; set; }

    public string? ToEmailid { get; set; }

    public string? Cc { get; set; }

    public string? Bcc { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public string? Attachment { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreatedBy { get; set; }
}
