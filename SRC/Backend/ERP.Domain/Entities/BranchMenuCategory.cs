namespace ERP.Domain.Entities;

public class BranchMenuCategory
{
    public Guid BranchId { get; set; }
    public Guid MenuCategoryId { get; set; }
    
    // Navigation properties
    public virtual Branch Branch { get; set; } = null!;
    public virtual MenuCategory MenuCategory { get; set; } = null!;
}
