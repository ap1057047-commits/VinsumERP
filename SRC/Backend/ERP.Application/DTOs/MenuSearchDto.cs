namespace ERP.Application.DTOs
{
    public class MenuSearchDto
    {
        public string? Text { get; set; }

        public string? FormUrl { get; set; }
        public string? ReactUrl { get; set; }
    }
    public class MenuItemDto
    {
        public double? MenuNo { get; set; } 
        public double? MainMenu { get; set; }
        public double? SubMenu { get; set; }
        public double? SubMenuChild { get; set; }
        public string? MenuDisplayName { get; set; }
        public string? FormUrl { get; set; }
        public string? ReactUrl { get; set; }
        public int? DisplaySrNo { get; set; }
        public double? FormVersion { get; set; }
        public DateTime? EntryDate { get; set; }
    }

}
