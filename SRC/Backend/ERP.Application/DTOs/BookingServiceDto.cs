namespace ERP.Application.DTOs
{
    public class BookingServiceReportRequest
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ReportType { get; set; }
        public string[] Origins { get; set; }
        public string[] Destinations { get; set; }
    }
}
