using Microsoft.AspNetCore.Identity;
using BAITAP_Buoi6.Models;

namespace BAITAP_Buoi6.Models 
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Member" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!roleResult.Succeeded)
                    {
                        foreach (var error in roleResult.Errors)
                        {
                            Console.WriteLine("ROLE ERROR: " + error.Description);
                        }
                    }
                }
            }

            var adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Admin",
                    Address = "HN",
                    EmailConfirmed = true
                };

                var createAdmin = await userManager.CreateAsync(adminUser, "123456");
                if (createAdmin.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine("TAO ADMIN THANH CONG");
                }
                else
                {
                    foreach (var error in createAdmin.Errors)
                    {
                        Console.WriteLine("ADMIN ERROR: " + error.Description);
                    }
                }
            }

            var memberEmail = "member@gmail.com";
            var memberUser = await userManager.FindByEmailAsync(memberEmail);

            if (memberUser == null)
            {
                memberUser = new ApplicationUser
                {
                    UserName = memberEmail,
                    Email = memberEmail,
                    FullName = "Member",
                    Address = "HCM",
                    EmailConfirmed = true
                };

                var createMember = await userManager.CreateAsync(memberUser, "123456");
                if (createMember.Succeeded)
                {
                    await userManager.AddToRoleAsync(memberUser, "Member");
                    Console.WriteLine("TAO MEMBER THANH CONG");
                }
                else
                {
                    foreach (var error in createMember.Errors)
                    {
                        Console.WriteLine("MEMBER ERROR: " + error.Description);
                    }
                }
            }
        }
    }
}