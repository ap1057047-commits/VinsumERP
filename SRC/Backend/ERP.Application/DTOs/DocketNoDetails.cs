using ERP.Domain.Entities.Current;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class DocketNoDetails
    {

        public long BookletNo { get; set; }
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public DateTime DispatchDate { get; set; }
        public long FromSeries { get; set; }
        public long ToSeries { get; set; }
        public long Quantity { get; set; }
        public int Used { get; set; }
        public string STATUS { get; set; }
        public string ReceivedBranch { get; set; }
        public string StationaryType { get; set; }

    }
}
