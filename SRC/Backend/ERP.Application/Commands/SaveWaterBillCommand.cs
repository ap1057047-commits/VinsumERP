using ERP.Application.DTOs;
using MediatR;

namespace ERP.Application.Commands;

public class SaveWaterBillCommand : IRequest<CommandResult>
{
    public string Branch { get; set; }
    public string Zone { get; set; }
    public string PropertyType { get; set; }
    public string BillNo { get; set; }
    public string VendorName { get; set; }
    public DateTime BillDate { get; set; }
    public DateTime BillingMonth { get; set; }
    public DateTime ReceivingDate { get; set; }
    public string Description { get; set; }
    public int StaffQty { get; set; }
    public int LabourQty { get; set; }
    public int AllQty { get; set; }
    public decimal AvrgLtr { get; set; }
    public decimal AvrgLtrPerMonth { get; set; }
    public string ItemName { get; set; }
    public int ItemSize { get; set; }
    public decimal UsedQty { get; set; }
    public decimal TotalUsedLtr { get; set; }
    public decimal Rate { get; set; }
    public decimal LastMonthAmnt { get; set; }
    public decimal Amount { get; set; }
    public decimal PerLitreCost { get; set; }
    public long ExtraWaterUsed { get; set; }
    public DateTime CheckDate { get; set; }
    public string Remarks { get; set; }
    public DateTime? SubmissionInAccount { get; set; }
    public string UTRDetails { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string CreatedBy { get; set; }
}

