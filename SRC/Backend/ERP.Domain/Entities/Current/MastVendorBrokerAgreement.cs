using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MastVendorBrokerAgreement
{
    public int AgreementNo { get; set; }

    public string? VehicleNo { get; set; }

    public string? VendorBrokerName { get; set; }

    public string? Branch { get; set; }

    public string? RouteType { get; set; }

    public string? Base { get; set; }

    public decimal? Amount { get; set; }

    public decimal? FixKm { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
