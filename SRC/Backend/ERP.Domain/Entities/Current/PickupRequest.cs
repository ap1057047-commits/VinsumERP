using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PickupRequest
{
    public int Id { get; set; }

    public string? RequestType { get; set; }

    public string? FromCustomerBranch { get; set; }

    public int? FromCustomer { get; set; }

    public string? FromCustomerLocation { get; set; }

    public string? ToCustomerBranch { get; set; }

    public string? ToCustomer { get; set; }

    public string? ToCustomerLocation { get; set; }

    public string? PickupType { get; set; }

    public string? PersonName { get; set; }

    public string? MobileNumber { get; set; }

    public string? Email { get; set; }

    public DateOnly? ExecuteDate { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public string? CustCode { get; set; }
}
