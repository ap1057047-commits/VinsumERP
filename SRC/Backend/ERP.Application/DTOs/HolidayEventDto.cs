namespace ERP.Application.DTOs
{
    public class HolidayEventDto
    {
        public string Title { get; set; }
        public string Start { get; set; } // Format: yyyy-MM-dd
        public string BackgroundColor { get; set; }
        public string ZoneCode { get; set; }
    }
}
