namespace ERP.Application.DTOs
{
    public class DaywiseConnectivityRequest
    {
        public string Type { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

    public class DaywiseConnectivityResponse
    {
        public List<string> Columns { get; set; }
        public List<Dictionary<string, object>> Rows { get; set; }
    }
}
