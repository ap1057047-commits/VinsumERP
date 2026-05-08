using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmvendorMaster
{
    public int AscmvendorMasterId { get; set; }

    public string VendorType { get; set; } = null!;

    public string VendorName { get; set; } = null!;

    public string? Address1 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Country { get; set; }

    public int? Pincode { get; set; }

    public string? ContactPerson { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? PanNo { get; set; }

    public string? AccountNo { get; set; }

    public string? AccountHolderName { get; set; }

    public string? BankName { get; set; }

    public string? Ifsccode { get; set; }

    public string? Gstno { get; set; }

    public string? Cgstno { get; set; }

    public string? Igstno { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }
}
