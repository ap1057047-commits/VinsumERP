using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmAutomail
{
    public int Id { get; set; }

    public string? Type { get; set; }

    public string? SubType { get; set; }

    public string? Mailid { get; set; }

    public string? Isactive { get; set; }
}
