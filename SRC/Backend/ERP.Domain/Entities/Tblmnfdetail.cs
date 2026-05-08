using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ERP.Domain.Entities;

[Keyless]
[Table("Tblmnfdetail")]
[Index("MnfDtlId", "MnfHdrId", "Dwbno", Name = "ClusteredIndex-20220307-161016")]
[Index("Dwbno", Name = "IX_MnfDetail_Dwbno")]
[Index("MnfDtlId", "MnfHdrId", "Dwbno", Name = "NonClusteredIndex-20220312-103843")]
[Index("Dwbno", Name = "Tblmnfdetail_Dwbno")]
[Index("MnfHdrId", Name = "Tblmnfdetail_MnfHdrId")]
[Index("PPcs", Name = "Tblmnfdetail_p_pcs")]
public partial class Tblmnfdetail
{
    public int MnfDtlId { get; set; }

    public int? MnfHdrId { get; set; }

    public int? MnfNo { get; set; }

    public long? Dwbno { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string FromBranch { get; set; } = null!;

    [StringLength(4)]
    [Unicode(false)]
    public string ToBrn { get; set; } = null!;

    [Column("weight", TypeName = "decimal(30, 2)")]
    public decimal? Weight { get; set; }

    [Column("pcs")]
    public long? Pcs { get; set; }

    [Column("Ack_Ind")]
    [StringLength(2)]
    [Unicode(false)]
    public string AckInd { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [Column("p_pcs")]
    public long? PPcs { get; set; }

    [Column("p_weight", TypeName = "decimal(30, 2)")]
    public decimal? PWeight { get; set; }

    [Column("NDR")]
    [StringLength(200)]
    [Unicode(false)]
    public string? Ndr { get; set; }

    [Column("Created_By")]
    [StringLength(10)]
    [Unicode(false)]
    public string? CreatedBy { get; set; }

    [Column("Created_On", TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }

    [Column("Modified_By")]
    [StringLength(10)]
    [Unicode(false)]
    public string? ModifiedBy { get; set; }

    [Column("Modified_On", TypeName = "datetime")]
    public DateTime? ModifiedOn { get; set; }

    [Column("podremark")]
    [StringLength(5)]
    [Unicode(false)]
    public string? Podremark { get; set; }

    [Column("EWAY_CLN_STATUS")]
    [StringLength(1)]
    [Unicode(false)]
    public string? EwayClnStatus { get; set; }
}
