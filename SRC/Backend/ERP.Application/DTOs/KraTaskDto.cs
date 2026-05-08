public class KRaTaskCreateDto
{
    public int DivCode { get; set; }
    public int BusinessUnit { get; set; }
    public string DeptCode { get; set; }
    public List<string> EmployeeIds { get; set; }
    public string KraId { get; set; }
    public string KraSubId { get; set; }
    public string ProjectName { get; set; }
    public string PriorityValue { get; set; }
    public DateTime AssignDate { get; set; }
    public DateTime CompletionDate { get; set; }
    public string Remarks { get; set; }
    public string Target { get; set; }
    public string AudUser { get; set; }
}