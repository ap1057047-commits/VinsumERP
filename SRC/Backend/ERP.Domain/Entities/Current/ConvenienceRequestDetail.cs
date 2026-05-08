using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConvenienceRequestDetail
{
    public int? RequestNo { get; set; }

    public string? ExpenseName { get; set; }

    public DateOnly? ExpenseDate { get; set; }

    public int? Amount { get; set; }

    public int? Distance { get; set; }

    public string? Location { get; set; }

    public string? Remarks { get; set; }

    public int? ApprovedAmt { get; set; }

    public string? ApprovedRemarks { get; set; }

    public int RequestDtlNo { get; set; }

    public int? CustomerCode { get; set; }

    public string? Purpose { get; set; }

    public string? Status { get; set; }

    public string? TripType { get; set; }
}
