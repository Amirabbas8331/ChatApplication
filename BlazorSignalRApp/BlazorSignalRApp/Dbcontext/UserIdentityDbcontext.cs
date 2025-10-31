using BlazorSignalRApp.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorSignalRApp.Dbcontext;

public class UserIdentityDbcontext:IdentityDbContext<User>
{
    public UserIdentityDbcontext(DbContextOptions<UserIdentityDbcontext> options):base(options) 
    {
        
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>().Property(x => x.Initials).HasMaxLength(5);
    }
}
