using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using WebMVC.Infrastructure.models;

namespace WebMVC;

public class RoleInitializer
{
    public static async Task InitializeAsync(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager)
    {
        string[] roles = { "admin", "doctor", "patient" };
        foreach (var role in roles)
        {
            if (await roleManager.FindByNameAsync(role) == null)
            {
                await roleManager.CreateAsync(new IdentityRole<int>(role));
            }
        }

        string adminEmail = "nikitaslobozhanin@knu.ua";
        if (await userManager.FindByNameAsync(adminEmail) == null)
        {
            User admin = new User { Email = adminEmail, UserName = adminEmail, Name = "Nikita Admin", Usertype = "Admin" };
            var result = await userManager.CreateAsync(admin, "Qwerty_1");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "admin");
            }
        }
    }
}