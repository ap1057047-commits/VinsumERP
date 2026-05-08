namespace ERP.Application.DTOs
{
    public class AccountScheduleDto
    {
        public string? SCHEDULE_CODE { get; set; }
        public string? SCHEDULE_DESC { get; set; }
        public string? GL_NATURE { get; set; }
        public string? STATUS { get; set; }
    }

    public class AccountScheduleSaveRequest
    {
        public List<AccountScheduleDto>? Items { get; set; }
        public string? User { get; set; }
    }

    public class AccountNatureDto
    {
        public string? Value { get; set; }
        public string? Text { get; set; }
    }

    public class NewScheduleCodeDto
    {
        public string? Code { get; set; }
    }
}
