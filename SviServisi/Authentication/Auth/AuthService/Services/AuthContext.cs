using Microsoft.EntityFrameworkCore;
using AuthService.Model;

namespace AuthService;

public class AuthContext : DbContext
{
    public DbSet<UserEntity> Users {get; set;}
    public AuthContext(DbContextOptions options) : base(options) {}
}