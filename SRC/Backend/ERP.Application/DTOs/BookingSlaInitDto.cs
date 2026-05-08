using ERP.Application.DTOs;

public class BookingSlaInitDto
{
    public List<DropdownItemDto> BookingBranches { get; set; }
    public List<DropdownItemDto> Consignors { get; set; }
    public List<DropdownItemDto> DeliveryBranches { get; set; }
    public List<BookingSlaGridDto> Grid { get; set; }
}
