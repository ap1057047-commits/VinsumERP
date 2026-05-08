using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpPassowrdEncLog
{
    public string? Emplid { get; set; }

    public string? PasswordEnc { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
