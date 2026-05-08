using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class PartChallanReceive
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int DwbNo { get; set; }
        
        public int? ManifestNo { get; set; }

        public string ManifestFromBranch { get; set; }

        public string ManifestToBranch { get; set; }

        public int ShortPieces { get; set; }

        public string Used { get; set; }
    }
}
