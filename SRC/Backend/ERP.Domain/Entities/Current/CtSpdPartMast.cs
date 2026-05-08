using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtSpdPartMast
{
    public int PartsId { get; set; }

    public string? PartNo { get; set; }

    public string? PartDesc { get; set; }

    public decimal? Length { get; set; }

    public decimal? Width { get; set; }

    public decimal? Height { get; set; }

    public decimal? Weight { get; set; }

    public int? Qnty { get; set; }

    public string? VndrCode { get; set; }

    public string? VndrName { get; set; }
}
