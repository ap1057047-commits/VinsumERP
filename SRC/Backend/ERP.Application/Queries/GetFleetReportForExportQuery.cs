namespace ERP.Application.Queries
{
    public class GetFleetReportForExportQuery
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
    }
}