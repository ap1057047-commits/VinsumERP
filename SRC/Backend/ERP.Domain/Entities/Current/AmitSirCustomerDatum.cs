using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AmitSirCustomerDatum
{
    public double? Srno { get; set; }

    public string? SupplierName { get; set; }

    public string? SupplierNameFirstLetter { get; set; }

    public string? City { get; set; }

    public string? StateName { get; set; }

    public double? StateIndex { get; set; }

    public string? ExactBillingCustomerIrrespectiveOfBranch { get; set; }

    public string? ExactLastBillingMonth { get; set; }

    public string? SmilliarBillingCustomerOnTheBasisOfInitialWord { get; set; }

    public string? NonExactLastBillingMonth { get; set; }

    public string? OtherThanBillingAnyTransectionWithExactName { get; set; }

    public string? OtherThanBillingAnyTransectionWithNonExactName { get; set; }
}
