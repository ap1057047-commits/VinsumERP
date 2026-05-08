namespace ERP.Application.DTOs
{
    public class SubLedgerItem
    {
        public string SUB_LEDGER_ID { get; set; }
        public string SUB_LEDGER_TYPE { get; set; }
        public string SUB_LEDGER_TYPE_DESC { get; set; }
        public string STATUS { get; set; }
        public string UPDATE_BY { get; set; }
        public string Update_Date { get; set; }
    }

    public class SubLedgerDto
    {
        public string SUB_LEDGER_ID { get; set; }
        public string SUB_LEDGER_TYPE { get; set; }
        public string SUB_LEDGER_TYPE_DESC { get; set; }
        public string STATUS { get; set; }
    }

    public class SubLedgerSaveRequest
    {
        public List<SubLedgerDto> Items { get; set; }
        public string User { get; set; }
    }

    public class SubLedgerSaveResponse
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
    }
}
