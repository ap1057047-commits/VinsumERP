using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class UnbilledRemark
{
    public int? BillCustomerCode { get; set; }

    public string? BillCustomerName { get; set; }

    public int? ConsignorCode { get; set; }

    public string? ConsignorName { get; set; }

    public int? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public int Dwbno { get; set; }

    public DateOnly? DwbDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? ProductCode { get; set; }

    public string? PaymentType { get; set; }

    public long? TotalPcs { get; set; }

    public decimal? ChrgWt { get; set; }

    public int? ChargeAmount { get; set; }

    public string? Status { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public DateOnly? PodDispatchDate { get; set; }

    public DateOnly? PodRecvDate { get; set; }

    public string? PodRecvBranch { get; set; }

    public string? PodStatus { get; set; }

    public string? DeliveryBrn { get; set; }

    public string? Remarks { get; set; }

    public DateTime? EntryOn { get; set; }

    public string? EntryBy { get; set; }

    public string? BillStatus { get; set; }

    public string? RemarkType { get; set; }

    public string? ConcernStatus { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? RaisedToBrn { get; set; }

    public string? RaisedToPrsn { get; set; }
}
