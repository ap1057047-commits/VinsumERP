namespace ERP.Application.DTOs
{
    public class CustomerLoginDetailResponse
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string Valid { get; set; }
        public List<CustMenuItemDto> Menu { get; set; }
    }
}
