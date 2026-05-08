namespace ERP.Application.DTOs
{
    public class BillPrintDocketDwiDto
    {
        public string Docket_No_ { get; set; }
        public string Invoice_No { get; set; }
        public string Book_Date { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Mode { get; set; }
        public decimal Weight { get; set; }
        public decimal Rate { get; set; }
        public decimal Freight { get; set; }
        public decimal ROV { get; set; }
        public decimal FOD_COD { get; set; }
        public decimal Fuel_Ch_ { get; set; }
        public decimal Coll_Ch_ { get; set; }
        public decimal Del_Ch_ { get; set; }
        public decimal Hamali { get; set; }
        public decimal Dkt_Ch_ { get; set; }
        public decimal Misc_Ch_ { get; set; }
        public decimal W_H_Ch_ { get; set; }
        public decimal Sub_Total { get; set; }
    }
}
