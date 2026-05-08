using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ZonalReview
{
    public DateOnly? Date { get; set; }

    public string? Branch { get; set; }

    public int? DocketFeed { get; set; }

    public int? WrongeDocketFeed { get; set; }

    public int? WrongeWeightDocketFeed { get; set; }

    public int? OntimeDocketFeed { get; set; }

    public int? PodReceive { get; set; }

    public int? PodPending { get; set; }

    public int? PodUploaded { get; set; }

    public int? PodUploadPending { get; set; }

    public int? PodDispatch { get; set; }

    public int? PodWithRemarks { get; set; }

    public int? BillReceive { get; set; }

    public int? BillSubmitted { get; set; }

    public int? BillReturn { get; set; }

    public int? BillUnsubmitted { get; set; }

    public int? AvgTimeBillSubmission { get; set; }

    public int? AvgTatFromDispatchToReceive { get; set; }

    public int? TotalTcs { get; set; }

    public int? OntimeTcs { get; set; }

    public int? DelayTcs { get; set; }

    public int? DcWithoutTcs { get; set; }

    public int? PcWithoutTcs { get; set; }

    public int? RcWithoutTcs { get; set; }

    public int? LcWithoutTcs { get; set; }

    public int? DrsCreated { get; set; }

    public int? DrsClosed { get; set; }

    public int? DrsPending { get; set; }

    public int? AvgDrsClosingTime { get; set; }

    public int? TotalDeployedVehicle { get; set; }

    public int? TotalMarketVehicle { get; set; }

    public int? OntimeMarketVehicle { get; set; }

    public int? DelayMarketVehicle { get; set; }

    public int? TotalVendorVehicle { get; set; }

    public int? OntimeVendorVehicle { get; set; }

    public int? DelayVendorVehicle { get; set; }

    public string? LoaUpdated { get; set; }

    public string? LoaSend { get; set; }

    public int? BookingDispatchToHub { get; set; }

    public int? ConnectToNextHub { get; set; }

    public int? IncomminFromOrigin { get; set; }

    public int? IncommingFromHub { get; set; }

    public int? TotalDocketDeliveryStock { get; set; }

    public int? TotalDocketDeliveryStockPhysical { get; set; }

    public int? AvgDeliveryStock { get; set; }

    public decimal? Outstanding030 { get; set; }

    public decimal? Outstanding3160 { get; set; }

    public decimal? OutstandingAbove60 { get; set; }

    public decimal? OverDueOutStanding { get; set; }

    public decimal? Payment030 { get; set; }

    public decimal? Payment3160 { get; set; }

    public decimal? PaymentAbove61 { get; set; }

    public int? TotalDeliveryWeight { get; set; }

    public decimal? TotalDeliveryCost { get; set; }

    public decimal? DeliveryPerKgCost { get; set; }

    public int? TotalPickupWeight { get; set; }

    public decimal? TotalPickupCost { get; set; }

    public decimal? PickupPerKgCost { get; set; }

    public int? DepsShort { get; set; }

    public int? DepsExcess { get; set; }

    public int? DepsDamage { get; set; }

    public int? DepsInterchange { get; set; }

    public int? TotalEwayBill { get; set; }

    public int? TomorrowExpire { get; set; }

    public int? ValidityExtended { get; set; }

    public int? BookingComparison { get; set; }

    public int? DeliveryComparison { get; set; }

    public int? NewCustomerAddedWithBusinessVolume { get; set; }

    public int? LostCustomerWithBusinessVolume { get; set; }

    public int? NoOfVisit { get; set; }

    public int? LeadGenerated { get; set; }

    public int? TotalRfqRecd { get; set; }

    public int? TotalQuotationSubmitted { get; set; }

    public int? FiveS { get; set; }

    public int? Sort { get; set; }

    public int? SetInOrder { get; set; }

    public int? Shine { get; set; }

    public int? Standardize { get; set; }

    public int? Sustain { get; set; }

    public int? TotalDocketReachAtDestination { get; set; }

    public int? OnTimeReachAtDestination { get; set; }

    public int? DelayReachAtDestination { get; set; }

    public int? PackagingPic { get; set; }

    public int? PackagingCustomer { get; set; }

    public int? CollectionDockets { get; set; }

    public int? IssueDockets { get; set; }

    public int? BundlingDetail { get; set; }

    public int? DocketFeeding { get; set; }

    public int? TotalStaff { get; set; }

    public decimal? CostOfStaff { get; set; }

    public int? StaffRolesResponsibility { get; set; }

    public int? Attenance { get; set; }

    public int? Present { get; set; }

    public int? Leave { get; set; }

    public int? AbsentWithRemarks { get; set; }

    public int? PcCreated { get; set; }

    public int? PcClosed { get; set; }

    public int? PcPending { get; set; }

    public int? AvgPcClosingTime { get; set; }

    public int? LcCreated { get; set; }

    public int? LcClosed { get; set; }

    public int? LcPending { get; set; }

    public int? AvgLcClosingTime { get; set; }

    public int? RcCreated { get; set; }

    public int? RcClosed { get; set; }

    public int? RcPending { get; set; }

    public int? AvgRcClosingTime { get; set; }
}
