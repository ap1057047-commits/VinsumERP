using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.Entities;

public class Menu
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(200)]
    public string Path { get; set; } = string.Empty;
    
    [MaxLength(50)]
    public string? Icon { get; set; }
    
    public Guid? MenuCategoryId { get; set; }
    
    public int DisplayOrder { get; set; } = 0;
    
    // Navigation properties
    public virtual MenuCategory? MenuCategory { get; set; }
    public virtual ICollection<BranchMenu> BranchMenus { get; set; } = new List<BranchMenu>();
    public virtual ICollection<AuthorizationPolicy> AuthorizationPolicies { get; set; } = new List<AuthorizationPolicy>();
}
