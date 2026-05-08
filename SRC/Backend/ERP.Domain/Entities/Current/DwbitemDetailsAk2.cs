using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbitemDetailsAk2
{
    public int? DwbId { get; set; }

    public int Dwbno { get; set; }

    public string? Refno { get; set; }

    public int? SrNo { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateTime? Date { get; set; }

    public int? Value { get; set; }

    public string? ConsignorPartNo { get; set; }

    public string? ConsigneePartNo { get; set; }

    public string? ItemSkuId { get; set; }

    public int? ItemQty { get; set; }

    public string? PalletId { get; set; }

    public int? Palletqty { get; set; }

    public int? PalletType { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }

    public string? Ewaybillno { get; set; }

    public DateOnly? Ewaybilldate { get; set; }

    public int? InvQty { get; set; }

    public string? GrnNumber { get; set; }

    public DateOnly? GrnDate { get; set; }

    public string? Asnnumber { get; set; }

    public int? New541Number { get; set; }
}
