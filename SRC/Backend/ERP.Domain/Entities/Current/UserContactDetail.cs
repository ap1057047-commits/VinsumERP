using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class UserContactDetail
{
    public string? Branch { get; set; }

    public string? UserName { get; set; }

    public string? Dept { get; set; }

    public string? Phone { get; set; }

    public string? CorrectBranch { get; set; }

    public string? CorrectUserName { get; set; }

    public string? CorrectDept { get; set; }

    public string? CorrectPhone { get; set; }
}
