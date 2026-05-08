using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerWiseSerialMaster
{
    public int Id { get; set; }

    public string? SerialNo { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedDate { get; set; }

    public int? KitQuantity { get; set; }

    public string? CustomerCode { get; set; }

    public string? Barcode { get; set; }
}
