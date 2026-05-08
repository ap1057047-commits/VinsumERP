using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class InvoiceDetails2
{
    public int DwbId { get; set; }

    public int Dwbno { get; set; }

    public string Refno { get; set; } = null!;

    public string SrNo { get; set; } = null!;

    public string InvoiceNo { get; set; } = null!;

    public DateOnly Date { get; set; }

    public double Value { get; set; }

    public string ConsignorPartNo { get; set; } = null!;

    public int ConsigneePartNo { get; set; }

    public string ItemSkuId { get; set; } = null!;

    public short ItemQty { get; set; }

    public string PalletId { get; set; } = null!;

    public byte Palletqty { get; set; }

    public string PalletType { get; set; } = null!;

    public DateOnly CreateDate { get; set; }

    public string ModifiedDate { get; set; } = null!;

    public short CreatedBy { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public double Ewaybillno { get; set; }

    public DateOnly Ewaybilldate { get; set; }

    public string InvQty { get; set; } = null!;

    public string GrnNumber { get; set; } = null!;

    public string GrnDate { get; set; } = null!;

    public string Asnnumber { get; set; } = null!;

    public string New541Number { get; set; } = null!;
}
