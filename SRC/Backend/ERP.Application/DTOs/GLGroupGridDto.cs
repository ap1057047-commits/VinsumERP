namespace ERP.Application.DTOs
{
    public record GLGroupGridDto
    (
        int GL_GROUP_CODE,
        string GL_GROUP_DESC,
        int SCHEDULE_CODE,
        string IsActive,
        string Update_User,
        DateTime Update_Date
    );
}
