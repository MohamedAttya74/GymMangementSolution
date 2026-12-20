using GymMangement.DAL.Data.DataSeeding;
using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.PL
{
    public static class ProgramExtensions
    {

        public static  async Task MigrateAndSeedDatabaseAsync( this WebApplication app  )
        {


            using var scope = app.Services.CreateScope();

            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var roleManger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); 
            var userManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(); 
            var PendingMigrations = await dbcontext.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
            {
                logger.LogInformation($"Applying {PendingMigrations.Count()} pending migrations...");
                await dbcontext.Database.MigrateAsync();
            }
            var SeedFolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbcontext, SeedFolderPath, logger);
           await IdentityDataSeeting.SeedIdentityDataAsync(roleManger , userManger , logger);



        }




    }
}
