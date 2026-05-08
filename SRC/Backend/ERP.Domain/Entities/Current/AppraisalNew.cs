using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AppraisalNew
{
    public int SrNo { get; set; }

    public int EmplId { get; set; }

    public string? FirstPerformance { get; set; }

    public string? SecondPerformance { get; set; }

    public string? ThirdPerformance { get; set; }

    public string? FourthPerformance { get; set; }

    public string? FifthPerformance { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? FinalSubmit { get; set; }

    public int? FirstMeet { get; set; }

    public string? FirstComment { get; set; }

    public int? SecondMeet { get; set; }

    public string? SecondComment { get; set; }

    public int? ThirdMeet { get; set; }

    public string? ThirdComment { get; set; }

    public int? FourthMeet { get; set; }

    public string? FourthComment { get; set; }

    public int? FifthMeet { get; set; }

    public string? FifthComment { get; set; }

    public int? SixthMeet { get; set; }

    public string? SixthComment { get; set; }

    public int? SeventhMeet { get; set; }

    public string? SeventhComment { get; set; }

    public int? EightMeet { get; set; }

    public string? EightComment { get; set; }

    public string? Step4Comment { get; set; }

    public int? Step5Meet { get; set; }

    public string? Step5Comment { get; set; }

    public string? MeetAndCommentFlag { get; set; }
}
