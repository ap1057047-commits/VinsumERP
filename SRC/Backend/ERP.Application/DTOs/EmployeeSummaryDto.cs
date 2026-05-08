public class EmployeeSummaryDto
{
    public string ACTR_CODE { get; set; }
    public string BRANCH_CODE { get; set; }
    public string BRANCH_NAME { get; set; }

    public int TOTAL_STAFF { get; set; }
    public int PUNCH_BY_MOBILE { get; set; }
    public int PUNCH_BY_BIOMAX { get; set; }

    public int TOTAL_STAFF_ON_OD { get; set; }
    public int TOTAL_STAFF_ON_LEAVE { get; set; }
    public int TOTAL_ABSENT { get; set; }

    public int IN_PUNCH_MISS { get; set; }
    public int OUT_PUNCH_MISS { get; set; }

    public int STAFF_LATE_COMING { get; set; }
    public int STAFF_EARLY_DEPARTURE { get; set; }
}