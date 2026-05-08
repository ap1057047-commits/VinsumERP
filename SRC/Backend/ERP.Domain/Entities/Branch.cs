using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.Entities;

public class Branch
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual ICollection<BranchMenu> BranchMenus { get; set; } = new List<BranchMenu>();
    public virtual ICollection<BranchMenuCategory> BranchMenuCategories { get; set; } = new List<BranchMenuCategory>();
    public virtual ICollection<UserBranch> UserBranches { get; set; } = new List<UserBranch>();
    public virtual ICollection<AuthorizationPolicy> AuthorizationPolicies { get; set; } = new List<AuthorizationPolicy>();
}
