using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtCustomerContract
{
    public int ContractId { get; set; }

    public string? FileUploadPath { get; set; }

    public string? Branch { get; set; }

    public string? CustomerCode { get; set; }

    public string? PurchaseHeadName { get; set; }

    public string? PMobNo { get; set; }

    public string? PEmailId { get; set; }

    public string? PDesignation { get; set; }

    public string? BillingPersonName { get; set; }

    public string? BMobNo { get; set; }

    public string? BEmailId { get; set; }

    public string? BDesignation { get; set; }

    public string? FinancePersonName { get; set; }

    public string? FMobNo { get; set; }

    public string? FEmailId { get; set; }

    public string? FDesignation { get; set; }

    public string? DispatchPersonName { get; set; }

    public string? DMobNo { get; set; }

    public string? DEmailId { get; set; }

    public string? DDesignation { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
