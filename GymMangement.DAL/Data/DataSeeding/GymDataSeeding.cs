using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymMangement.DAL.Data.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string SeedFolderPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {

                    var Plans = LoadDataFromJsonFile<Plan>(SeedFolderPath, "plans.json");
                    if (Plans.Any())
                    {
                        dbContext.Plans.AddRange(Plans);    // Add Locally
                        logger.LogInformation($"Plans seeded successfully With  Count : {Plans.Count} .");
                    }

                    if (dbContext.ChangeTracker.HasChanges())
                         await dbContext.SaveChangesAsync(ct); // Save to Database
                    
                    else
                        logger.LogInformation($"Plans Already seeded.");
                    
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex   , " Gym Data Seeding Failed.");
                throw; 
            }

        }
        private static List<T> LoadDataFromJsonFile<T>(string FolderPath, string FileName)
        {

            var FilePath = Path.Combine(FolderPath, FileName);
            if (!File.Exists(FilePath))
                throw new FileNotFoundException($"Seed Data File not found: {FilePath}");
            var Data = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(Data, options) ?? [];


        }

    }
}
