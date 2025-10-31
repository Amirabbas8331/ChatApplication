using BlazorSignalRApp.Dbcontext;
using Microsoft.EntityFrameworkCore;

namespace Asp.Net_Identity.Apply;

public static class MigrationManagement
{
    public static void ApplyMigration(this IApplicationBuilder app)
    {
       using IServiceScope scope= app.ApplicationServices.CreateScope();
       using UserIdentityDbcontext context = scope.ServiceProvider.GetRequiredService<UserIdentityDbcontext>();
        context.Database.Migrate();
    }
}
