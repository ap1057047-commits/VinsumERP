namespace ERP.Application.DTOs
{
    public class FleetReportQueryDto
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
    }

    public class FleetReportDto
    {
        public string FleetNo { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string FleetDate { get; set; }
        public string VehicleNo { get; set; }
        public string DriverName { get; set; }
        public string DriverNo { get; set; }
        public decimal FleetWeight { get; set; }
        public decimal StartingKm { get; set; }
        public decimal ClosingKm { get; set; }
        public string Via1 { get; set; }
        public string Via2 { get; set; }
        public string Via3 { get; set; }
        public string Via4 { get; set; }
        public string Via5 { get; set; }
        public string Via6 { get; set; }
        public string Via7 { get; set; }
        public string Via8 { get; set; }
        public string Via9 { get; set; }
        public string Via10 { get; set; }
        public string OperationCloseStatus { get; set; }
        public string FinalCloseStatus { get; set; }
        public string Remark { get; set; }
        public decimal AdvDieselRate { get; set; }
        public decimal AdvDieselQty { get; set; }
        public decimal AdvanceDiesel { get; set; }
        public decimal Toll { get; set; }
        public decimal Parking { get; set; }
        public decimal Permit { get; set; }
        public decimal Rto { get; set; }
        public decimal DriverExpense { get; set; }
        public decimal Loading { get; set; }
        public decimal Unloading { get; set; }
        public int TotalCln { get; set; }
        public int TotalRecCln { get; set; }
        public decimal MarketRate { get; set; }
        public decimal TotalDireCost { get; set; }
    }

}