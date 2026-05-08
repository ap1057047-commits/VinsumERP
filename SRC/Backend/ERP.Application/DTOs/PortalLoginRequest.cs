namespace ERP.Application.DTOs
{
    public class PortalLoginRequest
    {
        public string Type { get; set; }
        public string CorpCustCode { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string Valid { get; set; }
        public string CreatedBy { get; set; }
        public List<MenuItemSaveDto> Menu { get; set; }
    }

    public class MenuItemSaveDto
    {
        public string SRNO { get; set; }
        public string FORM_URL { get; set; }
        public string STATUS { get; set; }
        public string MENU_DISPLAY_NAME { get; set; }
    }
}
