using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmAccountsHistory
{
    public long? Id { get; set; }

    public string AccountName { get; set; } = null!;

    public string? Website { get; set; }

    public string? Type { get; set; }

    public string? Description { get; set; }

    public string? ParentAccount { get; set; }

    public long? Phone { get; set; }

    public string? BillingStreet { get; set; }

    public string? BillingState { get; set; }

    public string? BillingCity { get; set; }

    public long? BillingPostalCode { get; set; }

    public string? BillingCountry { get; set; }

    public string? ShippingStreet { get; set; }

    public string? ShippingState { get; set; }

    public string? ShippingCity { get; set; }

    public long? ShippingPostalCode { get; set; }

    public string? ShippingCountry { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
