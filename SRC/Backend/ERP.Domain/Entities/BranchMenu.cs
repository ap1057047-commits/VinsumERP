namespace ERP.Domain.Entities;

public class BranchMenu
{
    public Guid BranchId { get; set; }
    public Guid MenuId { get; set; }
    
    // Navigation properties
    public virtual Branch Branch { get; set; } = null!;
    public virtual Menu Menu { get; set; } = null!;
}
