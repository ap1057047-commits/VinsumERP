using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TestLogin
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Password { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }
}
