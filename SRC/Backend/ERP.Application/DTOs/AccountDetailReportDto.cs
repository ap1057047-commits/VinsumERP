using System.Collections.Generic;

namespace ERP.Application.DTOs
{
    public class BankOption
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    public class ReportTypeOption
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    public class AccountDetailReportResponse
    {
        public List<Dictionary<string, object>> Rows { get; set; }
    }
}
