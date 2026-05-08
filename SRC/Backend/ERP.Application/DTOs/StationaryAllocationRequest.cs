using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTOs
{
    public class StationaryAllocationRequest
    {

        public long BookletNo { get; set; }
        public string IssueBranch { get; set; }
        public long FromSeries { get; set; }
        public long ToSeries { get; set; }
        public int UserCode { get; set; }
        public string UserBranch { get; set; }
        public string BranchPrefix { get; set; }
        public string StationaryType { get; set; }


    }
}
