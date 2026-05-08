using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmPopaymentDetail
{
    public int Id { get; set; }

    public string CustomerCode { get; set; } = null!;

    public DateTime PaymentDate { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal? BalanceAmount { get; set; }

    public string? PaymentMode { get; set; }

    public string? ChequeNumber { get; set; }

    public DateTime? ChequeDate { get; set; }

    public string? BankName { get; set; }

    public int Ponumber { get; set; }

    public decimal? PoAmount { get; set; }

    public string? VendorCode { get; set; }

    public string? DeliveryLocation { get; set; }

    public string? DocketNumber { get; set; }

    public DateTime CreatedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }
}
