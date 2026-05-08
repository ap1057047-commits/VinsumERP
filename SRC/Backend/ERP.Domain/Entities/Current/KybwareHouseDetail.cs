using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybwareHouseDetail
{
    public int WareHouseDetailId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string EntityName { get; set; } = null!;

    public int TotalArea { get; set; }

    public decimal RentAmount { get; set; }

    public string LandlordName { get; set; } = null!;

    public decimal? SecurityDepositAmount { get; set; }

    public int? Length { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
