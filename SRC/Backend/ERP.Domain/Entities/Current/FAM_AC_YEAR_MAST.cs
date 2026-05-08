using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class FAM_AC_YEAR_MAST
    {
        public int CUR_MONTH { get; set; }

        public string? CLOSED_FLG { get; set; }

        public string? AUD_USER { get; set; }

        public DateTime AUD_DATE { get; set; }

        public string? AUD_BRANCH { get; set; }

        public string? AUD_BRANCH_TYPE { get; set; }

        public string? AUD_TRANSACTION_TYPE { get; set; }

        public int DIV_CODE { get; set; }

        public int AC_YEAR_CODE { get; set; }

        public string? AC_YEAR_DESC { get; set; }

        public DateTime BEGIN_DATE { get; set; }

        public DateTime END_DATE { get; set; }

    }
}
