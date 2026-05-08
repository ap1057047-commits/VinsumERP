using System.ComponentModel.DataAnnotations;

namespace ERP.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual ICollection<UserBranch> UserBranches { get; set; } = new List<UserBranch>();
    public virtual ICollection<AuthorizationPolicy> AuthorizationPolicies { get; set; } = new List<AuthorizationPolicy>();
}
