using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MarutiTruckTypeMst
{
    public int Id { get; set; }

    public int? SrNo { get; set; }

    public string? Lsp { get; set; }

    public string? RegNo { get; set; }

    public DateOnly? DateOfReg { get; set; }

    public string? Type { get; set; }

    public string? BsCategory { get; set; }

    public string? FuelType { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? IsActive { get; set; }
}
