using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    [Table("CM_IT_ASSET_MAST", Schema = "HRMSTEST")]
    public class CmItAssetMast
    {
        [Column("DIV_CODE")]
        public string? DivCode { get; set; }

        [Column("ASSET_CODE")]
        public string? AssetCode { get; set; }

        [Column("ASSET_NAME")]
        public string? AssetName { get; set; }

        [Column("VALID")]
        public string? Valid { get; set; } // 'VL' etc.
    }
}
