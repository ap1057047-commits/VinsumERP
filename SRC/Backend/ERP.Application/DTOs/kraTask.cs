public class KraTaskDto
{
    public string DeptCode { get; set; }
    public string EmplId { get; set; }
    public string FirstName { get; set; }

    public string GroupId { get; set; }     // KRASUB_ID ya GROUP ID
    public string KraId { get; set; }       // KRA_ID

    public string ProjectName { get; set; }
    public string Status { get; set; }      // PRIORITY_VALUE (H/M/L)

    public string AssignDate { get; set; }
    public string CompletionDate { get; set; }
}