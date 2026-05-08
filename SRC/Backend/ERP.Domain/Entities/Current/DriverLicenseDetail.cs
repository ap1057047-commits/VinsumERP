using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DriverLicenseDetail
{
    public long Id { get; set; }

    public string? ClientId { get; set; }

    public string LicenseNumber { get; set; } = null!;

    public string? State { get; set; }

    public string? Name { get; set; }

    public string? PermanentAddress { get; set; }

    public string? PermanentZip { get; set; }

    public string? TemporaryAddress { get; set; }

    public string? TemporaryZip { get; set; }

    public string? Citizenship { get; set; }

    public string? OlaName { get; set; }

    public string? OlaCode { get; set; }

    public string? Gender { get; set; }

    public string? FatherOrHusbandName { get; set; }

    public DateOnly? Dob { get; set; }

    public DateOnly? Doe { get; set; }

    public DateOnly? TransportDoe { get; set; }

    public DateOnly? Doi { get; set; }

    public DateOnly? TransportDoi { get; set; }

    public string? ProfileImage { get; set; }

    public string? HasImage { get; set; }

    public string? BloodGroup { get; set; }

    public string? VehicleClasses { get; set; }

    public string? LessInfo { get; set; }

    public string? AdditionalCheck { get; set; }

    public DateOnly? InitialDoi { get; set; }

    public string? CurrentStatus { get; set; }

    public long? ApiHitBy { get; set; }

    public DateTime? ApiHitOn { get; set; }
}
