using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NbdSheet
{
    public int Id { get; set; }

    public string? PipelineCustomer { get; set; }

    public string? CustomerType { get; set; }

    public string? TypeOfProduct { get; set; }

    public string? CustomerLocation { get; set; }

    public string? ContactPerson { get; set; }

    public long? ContactNumber { get; set; }

    public string? EmailId { get; set; }

    public string? MonthlyBusinessProjectVolumeValue { get; set; }

    public string? From { get; set; }

    public string? PaymentMode { get; set; }

    public string? ServiceWise { get; set; }

    public string? Status { get; set; }

    public string? StatusRemarks { get; set; }

    public string? AllignWithOperationRemark { get; set; }

    public string? AllignWithBillingDepartmentRemark { get; set; }

    public string? AllignWithHrAdminItCreditDepartmentRemarks { get; set; }

    public string? RemarksAndActionPlan { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? To { get; set; }
}
