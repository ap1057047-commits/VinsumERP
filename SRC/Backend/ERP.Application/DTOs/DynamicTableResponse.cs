namespace ERP.Application.DTOs
{
    public class DynamicTableResponse
    {
        public List<string> Columns { get; set; } = new();
        public List<List<string>> Rows { get; set; } = new();
    }
}
