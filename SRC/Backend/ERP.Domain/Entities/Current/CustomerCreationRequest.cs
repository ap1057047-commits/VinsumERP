using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerCreationRequest
{
    public string? RequestNo { get; set; }

    public DateOnly RequestDate { get; set; }

    public string RequestBranch { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string? PanNumber { get; set; }

    public string? Gstin { get; set; }

    public string? CustomerType { get; set; }

    public string? ContractCustomer { get; set; }

    public string? ResponsibleBranch { get; set; }

    public string? Mode { get; set; }

    public string? CustomerAddress { get; set; }

    public string? State { get; set; }

    public string? City { get; set; }

    public string? PinCode { get; set; }

    public string? CustomerEmail { get; set; }

    public string? BookingBranch { get; set; }

    public string? DeliveryBranch { get; set; }

    public int? MinLoad { get; set; }

    public string? Product { get; set; }

    public string? FreightBasis { get; set; }

    public int? CreditTerms { get; set; }

    public string? Remarks { get; set; }

    public string? LdName { get; set; }

    public string? LdDesignation { get; set; }

    public string? LdEmail { get; set; }

    public string? LdNumber { get; set; }

    public string? AbdName { get; set; }

    public string? AbdDesignation { get; set; }

    public string? AbdEmail { get; set; }

    public string? AbdNumber { get; set; }

    public DateTime EntryOn { get; set; }

    public string EntryBy { get; set; } = null!;

    public string? RequestStatus { get; set; }

    public string? ApprovedBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? ItApprovedBy { get; set; }

    public DateTime? ItApprovedDate { get; set; }

    public int? CorpCustCode { get; set; }

    public string? BillingAddress { get; set; }

    public string? BillingPincode { get; set; }

    public string? BillingEmail { get; set; }

    public string? HsnCode { get; set; }

    public string? BillPod { get; set; }

    public string? BillingRequirement { get; set; }

    public string? DeliverySystem { get; set; }

    public string? Alipl { get; set; }

    public string? Scm { get; set; }

    public string? Cargo { get; set; }

    public string? Trans { get; set; }
}
