namespace ERP.Application.DTOs
{
    public class FeedRouteReportResponse
    {
        public List<string> Columns { get; set; }
        public List<Dictionary<string, object>> Rows { get; set; }
    }

    public class FeedRouteTcsCheckResponse
    {
        public bool Exists { get; set; }
        public string Message { get; set; }
    }
}
