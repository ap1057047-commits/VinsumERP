using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrmEmployee
{
    public string Emplid { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? BirthCountry { get; set; }

    public string? BirthState { get; set; }

    public DateOnly? DateOfJoining { get; set; }

    public string? Gender { get; set; }

    public string? HighQual { get; set; }

    public string? HrStatus { get; set; }

    public string? PayrollStatus { get; set; }

    public string? MaritalStatus { get; set; }

    public string? EmailAddress { get; set; }

    public string? BloodGroup { get; set; }

    public string Religion { get; set; } = null!;

    public string? PanNo { get; set; }

    public double? AdharNo { get; set; }

    public string? Passport { get; set; }

    public DateOnly? EffectiveDate { get; set; }

    public string? EmployeeType { get; set; }

    public string? HrReason { get; set; }

    public string? SupervisorId { get; set; }

    public int? EffectiveSeq { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? FileNumber { get; set; }

    public string? FatherName { get; set; }

    public int? MobileNo1 { get; set; }

    public int? MobileNo2 { get; set; }

    public double? ContactNo1 { get; set; }

    public double? ContactNo2 { get; set; }

    public int? CompanyCode { get; set; }

    public string? NotEnrolled { get; set; }

    public string? MobImei { get; set; }

    public string? RefreshedToken { get; set; }

    public string? OfficeEmailAddress { get; set; }
}
