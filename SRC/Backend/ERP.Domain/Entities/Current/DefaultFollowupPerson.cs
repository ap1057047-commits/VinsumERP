using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DefaultFollowupPerson
{
    public int Id { get; set; }

    public int? Emplid { get; set; }

    public string? Degination { get; set; }

    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public string? ActiveStatus { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
