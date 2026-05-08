using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class QueryRole
{
    public int Id { get; set; }

    public int? Emplid { get; set; }

    public string? DatabaseName { get; set; }

    public string? SelectRole { get; set; }

    public string? UpdateRole { get; set; }

    public string? InsertRole { get; set; }

    public string? DeleteRole { get; set; }

    public string? DropRole { get; set; }
}
