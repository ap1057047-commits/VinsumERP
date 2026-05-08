namespace ERP.Domain.Entities;

public class UserBranch
{
    public Guid UserId { get; set; }
    public Guid BranchId { get; set; }
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual Branch Branch { get; set; } = null!;
}
