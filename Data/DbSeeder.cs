using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MySalesMvc.Web.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await ctx.Database.MigrateAsync();

            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var email = "admin@mysales.local";
            if (await userMgr.FindByEmailAsync(email) is null)
            {
                var u = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await userMgr.CreateAsync(u, "Admin@123");
            }
        }
    }
}
