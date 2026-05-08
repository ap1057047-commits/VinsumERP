using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MstBrand
{
    public int BrandId { get; set; }

    public string? BrandName { get; set; }

    public bool? Isactive { get; set; }

    public string? About { get; set; }

    public string? ImgPath { get; set; }
}
