namespace ERP.Application.DTOs
{
    public record GLGroupCodeResponse
    (
        string NewGroupCode,
        List<DropdownOptionDto> GroupCodes
    );
}
