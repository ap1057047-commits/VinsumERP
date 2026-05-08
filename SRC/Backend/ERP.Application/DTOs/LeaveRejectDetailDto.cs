public class LeaveRejectDto
{
    public string SR_NO { get; set; }
    public string BRANCH_CODE { get; set; }
    public string DEPT_NAME { get; set; }
    public string EMPLID { get; set; }
    public string EMP_NAME { get; set; }
    public string LEAVE_TYPE { get; set; }
    public string STATUS { get; set; }
    public string FROM_DATE { get; set; }
    public string TO_DATE { get; set; }
    public int LOP_DAYS { get; set; }
    public decimal REMAINING_LEAVE_BALANCE { get; set; }
    public string USER_REMARKS { get; set; }
    public string APPROVER_NAME { get; set; }
    public string APPROVER_REMARK { get; set; }
    public string APPROVED_ON { get; set; }
    public string COMP_OFF_DATE { get; set; }
    public decimal AVILABLE_LEAVE { get; set; }
    public string LEAVE_ENTRY_SOURCE { get; set; }
}