using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerSatisfactionQue
{
    public string QuestionId { get; set; } = null!;

    public string? Question { get; set; }
}
