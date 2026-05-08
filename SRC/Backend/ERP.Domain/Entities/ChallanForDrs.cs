using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class ChallanForDrs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ChallanForDrsId { get; set; }

        public int MnfHdrId { get; set; }

        public DateTime? EntryOn { get; set; }

        public string EntryBy { get; set; }
    }
}
