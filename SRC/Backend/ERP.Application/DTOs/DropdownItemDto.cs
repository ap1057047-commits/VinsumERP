namespace ERP.Application.DTOs
{
    public class DropdownItemDto
    {
        public string Text { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }
    public class DropdownDto
    {
        public string TEXT { get; set; }
        public string VAL { get; set; }
    }
    public class DropdownOptionDto
    {
        public string Value { get; set; }
        public string Label { get; set; }
    }
}