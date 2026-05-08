using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConvenienceRequestHeader
{
    public int RequestNo { get; set; }

    public int? Emplid { get; set; }

    public DateOnly? RequestDate { get; set; }

    public DateTime? VisitFromDate { get; set; }

    public string? VisitLocation { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? Purpose { get; set; }

    public int? ManagerCode { get; set; }

    public string? FirstApprovalStatus { get; set; }

    public int? FirstApprovalBy { get; set; }

    public DateTime? FirstApprovalDate { get; set; }

    public string? FirstApprovalRemarks { get; set; }

    public string? SecondApprovalStatus { get; set; }

    public int? SecondApprovalBy { get; set; }

    public DateTime? SecondApprovalDate { get; set; }

    public string? SecondApprovalRemarks { get; set; }

    public DateTime? EntryDate { get; set; }

    public int? EntryBy { get; set; }

    public string? ManagerMailId { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public string? FilePath { get; set; }

    public DateTime? VisitToDate { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public string? PaymentBy { get; set; }

    public string? ThirdApprovalStatus { get; set; }

    public int? ThirdApprovalBy { get; set; }

    public DateTime? ThirdApprovalDate { get; set; }

    public string? ThirdApprovalRemarks { get; set; }

    public string? FourthApprovalStatus { get; set; }

    public int? FourthApprovalBy { get; set; }

    public DateTime? FourthApprovalDate { get; set; }

    public string? FourthApprovalRemarks { get; set; }
}
