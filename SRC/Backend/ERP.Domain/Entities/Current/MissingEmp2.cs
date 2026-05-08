using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MissingEmp2
{
    public byte DivCode { get; set; }

    public byte BusinessUnit { get; set; }

    public int Emplid { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public DateTime DateOfBirth { get; set; }

    public string? BirthCountry { get; set; }

    public string? BirthState { get; set; }

    public DateTime DateOfJoining { get; set; }

    public string Gender { get; set; } = null!;

    public string HrStatus { get; set; } = null!;

    public string PayrollStatus { get; set; } = null!;

    public string MaritalStatus { get; set; } = null!;

    public string? Anniversary { get; set; }

    public string PersonalEmail { get; set; } = null!;

    public string? OfficeEmail { get; set; }

    public long PersonalMobile { get; set; }

    public string? OfficialMobile { get; set; }

    public string BloodGroup { get; set; } = null!;

    public string Religion { get; set; } = null!;

    public string PanNo { get; set; } = null!;

    public long AdharNo { get; set; }

    public string? Passport { get; set; }

    public string? ResignDate { get; set; }

    public string EmployeeType { get; set; } = null!;

    public string HrReason { get; set; } = null!;

    public int SupervisorId { get; set; }

    public int ManagerId { get; set; }

    public string? EffectiveSeq { get; set; }

    public int FileNumber { get; set; }

    public string NotEnrolled { get; set; } = null!;

    public string? MobImei { get; set; }

    public long? UanNo { get; set; }

    public string PfApplicable { get; set; } = null!;

    public string? EsiNo { get; set; }

    public bool? EsiApplicable { get; set; }

    public string? MedInsNo { get; set; }

    public string ImgPath { get; set; } = null!;

    public string CAddress { get; set; } = null!;

    public string CState { get; set; } = null!;

    public string CCity { get; set; } = null!;

    public int CPincode { get; set; }

    public string PAddress { get; set; } = null!;

    public string PState { get; set; } = null!;

    public string PCity { get; set; } = null!;

    public int PPincode { get; set; }

    public string BankBranch { get; set; } = null!;

    public string BankName { get; set; } = null!;

    public string IfscCode { get; set; } = null!;

    public long AccountNo { get; set; }

    public string RoamingPunch { get; set; } = null!;

    public int AudUser { get; set; }

    public DateTime AudDate { get; set; }

    public int? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }

    public string? ConfirmationDate { get; set; }

    public string? BranchManagerId { get; set; }

    public string? HrmFcmToken { get; set; }

    public byte Cosine { get; set; }

    public byte FaceRecognitionStatus { get; set; }

    public string BranchCode { get; set; } = null!;

    public byte CatCode { get; set; }

    public byte DeptCode { get; set; }

    public short JobFunctionId { get; set; }
}
