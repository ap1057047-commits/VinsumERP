using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmdAutoMail
{
    public int Id { get; set; }

    public string? Subject { get; set; }

    public string? ToMail { get; set; }

    public string? CcMail { get; set; }

    public string? BccMail { get; set; }

    public string? CreatedBy { get; set; }

    public string? Isacttive { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
