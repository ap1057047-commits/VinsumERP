using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CompanyMaster
{
    public int? CompanyCode { get; set; }

    public string? CompanyName { get; set; }

    public string? CorpAddress1 { get; set; }

    public string? CorpAddress2 { get; set; }

    public string? CorpAddress3 { get; set; }

    public string? CityCode { get; set; }

    public string? Pincode { get; set; }

    public string? Telephone { get; set; }

    public string? Email { get; set; }

    public string? WebSite { get; set; }

    public string? Fax { get; set; }

    public string? Pannumber { get; set; }

    public string? Tannumber { get; set; }

    public string? Lstno { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? LastModifiedBy { get; set; }

    public DateOnly? LastModifiedOn { get; set; }

    public string? IsActive { get; set; }

    public int? Id { get; set; }

    public string? ModifiedData { get; set; }

    public string? ModifyBy { get; set; }

    public int SerialNo { get; set; }
}
