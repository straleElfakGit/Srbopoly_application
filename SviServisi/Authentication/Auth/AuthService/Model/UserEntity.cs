using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AuthService.Model;

[Index(nameof(Username), IsUnique = true)]
public class UserEntity
{
    [Key]
    public int ID { get; set; }
    [Required]
    [MaxLength(20)]
    public string Username { get; set; } = String.Empty;
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    public int Points { get; set; }
}
