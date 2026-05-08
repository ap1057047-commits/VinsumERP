using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmMenuMaster
{
    public int MenuId { get; set; }

    public int ParentMenuId { get; set; }

    public int SequenceNo { get; set; }

    public int SrNo { get; set; }

    public string? MenuDesc { get; set; }

    public string? Description { get; set; }

    public string NavigateUrl { get; set; } = null!;

    public string? Cssfont { get; set; }

    public string? MenuStatus { get; set; }

    public string? VersionNo { get; set; }

    public string? HelpFolder { get; set; }

    public string? HelpManualName { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? AppName { get; set; }

    public int Id { get; set; }

    public string? Action { get; set; }

    public string? Area { get; set; }

    public string? BranchFlg { get; set; }

    public string? Controller { get; set; }

    public string? ContrFlg { get; set; }

    public string? CrpoFlg { get; set; }

    public string? DivCode { get; set; }

    public string? HubFlg { get; set; }
}
