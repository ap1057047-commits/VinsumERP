using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtRentMonthlyApproval
{
    public int Id { get; set; }

    public string? ApproveFlag { get; set; }

    public long? JournalVoucher { get; set; }

    public DateOnly? JournalVoucherDate { get; set; }

    public string? ApprovalUser { get; set; }

    public DateTime? ApprovalDate { get; set; }
}
