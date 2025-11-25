using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NasiKandaq.Domain.Entities;

[Table("blacklisted_tokens")]
public class BlacklistedToken
{
    [Key]
    [Column("id")]
    public int Id { get; set; }
    
    [Required]
    [Column("token")]
    [MaxLength(512)]
    public string Token { get; set; } = string.Empty;
    
    [Required]
    [Column("expires_at")]
    public DateTime ExpiresAt { get; set; }
    
    [Required]
    [Column("blacklisted_at")]
    public DateTime BlacklistedAt { get; set; } = DateTime.UtcNow;
    
}