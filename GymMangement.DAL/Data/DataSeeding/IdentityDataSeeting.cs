using GymMangement.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.DAL.Data.DataSeeding
{
    public static class IdentityDataSeeting
    {

        public static async Task SeedIdentityDataAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger, CancellationToken ct = default)
        {

            try
            {
                // Check  If there is Any Users 
                bool hasUsers = await userManager.Users.AnyAsync(ct);
                bool hasRoles = await roleManager.Roles.AnyAsync(ct);
                if (hasRoles && hasUsers) return;

                // Create Roles Manual Before To Do Create 
                var roles = new List<IdentityRole>()
                {
                    new IdentityRole ("SuperAdmin"),
                    new IdentityRole ("Admin"),
                };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name!))
                    {
                        var roleResult = await roleManager.CreateAsync(role);
                        if (!roleResult.Succeeded)
                        {
                            // Log Error 
                            logger.LogError($"Failed To Create Role : {role.Name} : {string.Join(" ; ", roleResult.Errors.Select(x => x.Description))}");
                        }
                    }
                }

                if (!hasUsers)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Mohamed",
                        LastName = "Attya",
                        Email = "mohamedattya950@gmail.com",
                        UserName = "MohamedAttya",
                        PhoneNumber = "01116321113"
                    };
                    // Create User  
                    var MainAdminResult = await userManager.CreateAsync(MainAdmin, "MoAttya@123");
                    if (!MainAdminResult.Succeeded)
                    {
                        // log error 
                        logger.LogError($"Failed To Create User  : {string.Join(" ; ", MainAdminResult.Errors.Select(x => x.Description))}");
                    }

                    // Assign Role To User 
                    var AssignResult = await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");
                    if (!AssignResult.Succeeded)
                    {
                        logger.LogError($"Failed To Assign This User To The Role : {string.Join(" ; ", AssignResult.Errors.Select(x => x.Description))}");
                    }

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Attya",
                        LastName = "Mohamed",
                        Email = "attyamohamed950@gmail.com",
                        UserName = "AttyaMohamed",
                        PhoneNumber = "01001545338"
                    };

                    var AdminResult = await userManager.CreateAsync(Admin, "MoAttya@123");
                    if (!AdminResult.Succeeded)
                    {
                        logger.LogError($"Failed To Create User  : {string.Join(" ; ", AdminResult.Errors.Select(x => x.Description))}");
                    }

                    // Assign 
                    var AssignAdminResdult = await userManager.AddToRoleAsync(Admin, "Admin");
                    if (!AssignAdminResdult.Succeeded)
                    {
                        logger.LogError($"Failed To Assign This User To The Role  : {string.Join(" ; ", AssignAdminResdult.Errors.Select(x => x.Description))}");
                    }

                    logger.LogInformation("Identity Data seeded ");
                }

                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Identity Seeding Failed");
                return; 
            }


        }
    }
}
