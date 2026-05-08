using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FundTransferRequestDetail
{
    public int Id { get; set; }

    public string? NatureOfExpense { get; set; }

    public string? IsActive { get; set; }
}
