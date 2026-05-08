using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqDataHistory
{
    public string? RfqNo { get; set; }

    public int? ReqId { get; set; }

    public DateOnly? RfqDate { get; set; }

    public string? Branch { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerEmail { get; set; }

    public int? CustomerContact1 { get; set; }

    public int? CustomerContact2 { get; set; }

    public int? MinLoad { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? CurrentCompetitor { get; set; }

    public int? MonthyVolume { get; set; }

    public string? BookingLocation { get; set; }

    public string? DeliveryLocation { get; set; }

    public string? DeliveryCustomer { get; set; }

    public string? PackagingType { get; set; }

    public string? ProductType { get; set; }

    public string? ProductDimension { get; set; }

    public string? TransportationMode { get; set; }

    public string? SpaceRequired { get; set; }

    public string? WarehouseLocation { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovedStatus { get; set; }

    public string? CustomerContact { get; set; }

    public string? CustomerAddress { get; set; }

    public string? ContactPerson { get; set; }

    public string? ContactPersonDesignation { get; set; }

    public string? Remarks { get; set; }

    public string? LastUpdated { get; set; }

    public string? SkilledStaff { get; set; }

    public string? UnskilledStaff { get; set; }

    public string? MaterialInOut { get; set; }

    public string? LeadNo { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
