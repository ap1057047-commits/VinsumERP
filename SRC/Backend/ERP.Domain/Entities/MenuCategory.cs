using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.Entities;

public class MenuCategory
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(200)]
    public string? Description { get; set; }
    
    [MaxLength(50)]
    public string? Icon { get; set; }
    
    public int DisplayOrder { get; set; } = 0;
    
    // Navigation properties
    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
    public virtual ICollection<BranchMenuCategory> BranchMenuCategories { get; set; } = new List<BranchMenuCategory>();
}
