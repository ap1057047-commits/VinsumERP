public class LeaveActionDto
{
    public string DivCode { get; set; }
    public string EmpId { get; set; }
    public string SrNo { get; set; }
    public string Status { get; set; } // A = Approve, R = Reject
    public string Approver { get; set; }
    public string Remark { get; set; }
}