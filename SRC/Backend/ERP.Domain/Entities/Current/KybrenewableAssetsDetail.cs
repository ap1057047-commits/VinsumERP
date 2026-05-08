using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybrenewableAssetsDetail
{
    public int RenewableAssetsDetailId { get; set; }

    public string BranchCode { get; set; } = null!;

    public int? WeightingScale { get; set; }

    public DateTime? CallibrationDate { get; set; }

    public string? CallibrationDateRemarks { get; set; }

    public int? FireExtinguisher { get; set; }

    public DateTime? RefillingDate { get; set; }

    public string? RefillingDateRemarks { get; set; }

    public int? FireHydrants { get; set; }

    public DateTime? FireHydrantsInstallationDate { get; set; }

    public string? FireHydInstallationDateRemarks { get; set; }

    public string? GensetName { get; set; }

    public string? GensetFuelType { get; set; }

    public int? Cctv { get; set; }

    public string? CctvinstallLocation { get; set; }

    public int? CompanyCar { get; set; }

    public string? CarMakeAndModel { get; set; }

    public string? MakeAndModelRemarks { get; set; }

    public int? CompanyBike { get; set; }

    public string? BikeMakeAndModel { get; set; }

    public string? BikeMakeAndModelRemarks { get; set; }

    public string? SecurityGuradDeployed { get; set; }

    public int? SecurityGuradCount { get; set; }

    public string? SecurityGuradDeployedRemarks { get; set; }

    public string? RegistrationCertificate { get; set; }

    public string? LicenceDisplay { get; set; }

    public string? LicenceDisplayRemarks { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
