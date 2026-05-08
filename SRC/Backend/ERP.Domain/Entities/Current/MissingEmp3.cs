using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MissingEmp3
{
    public byte DivCode { get; set; }

    public byte BusinessUnit { get; set; }

    public int Emplid { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateTime DateOfBirth { get; set; }

    public string BirthCountry { get; set; } = null!;

    public string? BirthState { get; set; }

    public DateTime DateOfJoining { get; set; }

    public string Gender { get; set; } = null!;

    public string HrStatus { get; set; } = null!;

    public string PayrollStatus { get; set; } = null!;

    public string MaritalStatus { get; set; } = null!;

    public DateTime? Anniversary { get; set; }

    public string PersonalEmail { get; set; } = null!;

    public string? OfficeEmail { get; set; }

    public long PersonalMobile { get; set; }

    public long? OfficialMobile { get; set; }

    public string? BloodGroup { get; set; }

    public string Religion { get; set; } = null!;

    public string? PanNo { get; set; }

    public long AdharNo { get; set; }

    public string? Passport { get; set; }

    public DateTime ResignDate { get; set; }

    public string EmployeeType { get; set; } = null!;

    public string HrReason { get; set; } = null!;

    public int SupervisorId { get; set; }

    public int ManagerId { get; set; }

    public byte? EffectiveSeq { get; set; }

    public int FileNumber { get; set; }

    public string? NotEnrolled { get; set; }

    public double? MobImei { get; set; }

    public long? UanNo { get; set; }

    public bool PfApplicable { get; set; }

    public long? EsiNo { get; set; }

    public bool EsiApplicable { get; set; }

    public string? MedInsNo { get; set; }

    public string? ImgPath { get; set; }

    public string? CAddress { get; set; }

    public string? CState { get; set; }

    public string? CCity { get; set; }

    public int? CPincode { get; set; }

    public string? PAddress { get; set; }

    public string? PState { get; set; }

    public string? PCity { get; set; }

    public int? PPincode { get; set; }

    public string? BankBranch { get; set; }

    public string? BankName { get; set; }

    public string? IfscCode { get; set; }

    public long? AccountNo { get; set; }

    public bool RoamingPunch { get; set; }

    public int AudUser { get; set; }

    public DateTime AudDate { get; set; }

    public int LastUpdUser { get; set; }

    public DateTime LastUpdDate { get; set; }

    public string? ConfirmationDate { get; set; }

    public int? BranchManagerId { get; set; }

    public string? HrmFcmToken { get; set; }

    public byte Cosine { get; set; }

    public byte FaceRecognitionStatus { get; set; }

    public string BranchCode { get; set; } = null!;

    public byte CatCode { get; set; }

    public byte DeptCode { get; set; }

    public short JobFunctionId { get; set; }
}
