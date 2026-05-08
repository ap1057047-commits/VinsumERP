using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybbranchDetail
{
    public int KnowYourBranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string BranchAddress { get; set; } = null!;

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? BranchInchargeName { get; set; }

    public string? ContactIncharge { get; set; }

    public string? ZonalManagerName { get; set; }

    public string? ContactZonal { get; set; }

    public string? Region { get; set; }

    public string? Zone { get; set; }

    public string? NearestHubName { get; set; }

    public int? NearestHubDistance { get; set; }

    public int? TransitTimeFromHub { get; set; }

    public string? AddressBoardDisplay { get; set; }

    public string? VinsumGstno { get; set; }

    public string? VinsumGstcertification { get; set; }

    public string? Scmllpgstno { get; set; }

    public string? Scmgstcertification { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
