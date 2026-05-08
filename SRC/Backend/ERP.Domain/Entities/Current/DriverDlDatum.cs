using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DriverDlDatum
{
    public long Id { get; set; }

    public string? ClientId { get; set; }

    public string? LicenseNumber { get; set; }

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

    public DateTime? Dob { get; set; }

    public DateTime? Doe { get; set; }

    public DateTime? TransportDoe { get; set; }

    public DateTime? Doi { get; set; }

    public DateTime? TransportDoi { get; set; }

    public string? ProfileImage { get; set; }
}
