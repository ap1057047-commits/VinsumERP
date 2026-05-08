using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MstCompany
{
    public int CompanyId { get; set; }

    public string? CompanyCode { get; set; }

    public string CompanyName { get; set; } = null!;

    public string LegalEntityType { get; set; } = null!;

    public string? CompanyDescription { get; set; }

    public string? TaxId { get; set; }

    public string? VatNumber { get; set; }

    public string? BusinessRegistrationNumber { get; set; }

    public string? DunsNumber { get; set; }

    public DateOnly IncorporationDate { get; set; }

    public byte FiscalYearStartMonth { get; set; }

    public string HeadquartersAddressLine1 { get; set; } = null!;

    public string? HeadquartersAddressLine2 { get; set; }

    public string HeadquartersCity { get; set; } = null!;

    public string HeadquartersStateProvince { get; set; } = null!;

    public string HeadquartersPostalCode { get; set; } = null!;

    public string HeadquartersCountryCode { get; set; } = null!;

    public string PrimaryPhone { get; set; } = null!;

    public string? SecondaryPhone { get; set; }

    public string PrimaryEmail { get; set; } = null!;

    public string? SecondaryEmail { get; set; }

    public string? WebsiteUrl { get; set; }

    public string BaseCurrencyCode { get; set; } = null!;

    public string? StandardPaymentTerms { get; set; }

    public string? LinkedinUrl { get; set; }

    public string? TwitterHandle { get; set; }

    public string? FacebookUrl { get; set; }

    public string? IndustrySector { get; set; }

    public string? EmployeeCountBand { get; set; }

    public string? AnnualRevenueBand { get; set; }

    public int? ParentCompanyId { get; set; }

    public bool Isactive { get; set; }

    public bool Ispubliclytraded { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int CreatedBy { get; set; }

    public int LastModifiedBy { get; set; }

    public string? UnqCode { get; set; }

    public virtual ICollection<MstCompany> InverseParentCompany { get; set; } = new List<MstCompany>();

    public virtual MstCompany? ParentCompany { get; set; }
}
