using System.Collections.Generic;

namespace ERP.Application.DTOs
{
    public class UserEntryItem
    {
        public string? RoleName { get; set; }
        public string? Descr { get; set; }
        public string? UserName { get; set; }
        public string? BranchCode { get; set; }
        public string? UserCode { get; set; }
        public string? ApprovalLevel { get; set; }
        public string? Zone { get; set; }
        public int SrNo { get; set; }
    }

    public class BranchEntryResponse
    {
        public List<RoleItem>? Roles { get; set; }
        public List<BranchRoleItem>? Branches { get; set; }
        public string? Limit { get; set; }
        public List<BranchEntryItem>? Entries { get; set; }
    }

    public class BranchEntryItem
    {
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string ApprovalLevel { get; set; }
        public string Status { get; set; }
        public int SrNo { get; set; }
    }

    public class RoleItem
    {
        public string? MenuId { get; set; }
        public bool IsChecked { get; set; }
        public string? RoleName { get; set; }
        public string? Descr { get; set; }
    }

    public class BranchRoleItem
    {
        public string? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? RoleName { get; set; }
        public string? Descr { get; set; }
    }

    public class SavePayload
    {
        public string Mode { get; set; } // USER or BRANCH
        public string UserCode { get; set; }
        public string Branch { get; set; }
        public string Limit { get; set; }
        public List<SaveItem> Items { get; set; }
    }

    public class SaveItem
    {
        public string UserCode { get; set; }
        public bool Checked { get; set; }
        public string ApprovalLevel { get; set; }
    }
}
