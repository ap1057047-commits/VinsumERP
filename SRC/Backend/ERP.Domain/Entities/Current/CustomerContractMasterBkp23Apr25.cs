using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerContractMasterBkp23Apr25
{
    public int ContractId { get; set; }

    public int CustomerId { get; set; }

    public string? ContractNumber { get; set; }

    public string? ContractTitle { get; set; }

    public DateOnly? ContractDate { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? ContractType { get; set; }

    public decimal? ContractValue { get; set; }

    public string? Currency { get; set; }

    public string? PaymentTerms { get; set; }

    public int? CreditDays { get; set; }

    public int? CycleDays { get; set; }

    public string? Status { get; set; }

    public DateOnly? RenewalDate { get; set; }

    public bool? IsAutoRenewal { get; set; }

    public string? TerminationReason { get; set; }

    public string? Remarks { get; set; }

    public long? DailyTarget { get; set; }

    public long? MonthlyTarget { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
