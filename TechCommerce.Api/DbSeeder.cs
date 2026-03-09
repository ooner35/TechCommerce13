using Microsoft.AspNetCore.Identity;
using TechCommerce.Domain.Identity;
using TechCommerce.Persistence.Common;

namespace TechCommerce.Api;

public class DbSeeder
{
    public static async Task SeedData(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

		try
		{
			var userManager = scope.ServiceProvider.GetService<UserManager<AppUser>>();
			var roleManager = scope.ServiceProvider.GetService<RoleManager<IdentityRole>>();

			if (!userManager.Users.Any())
			{
				var user = new AppUser
				{
					FirstName = "Super",
					LastName = "Admin",
					UserName = "super.admin",
					Email = "admin@techcommerce.com",
					EmailConfirmed = true,
					SecurityStamp = Guid.NewGuid().ToString()
				};

				if (await roleManager.RoleExistsAsync(Roles.SuperAdmin) == false)
				{
					var roleResult = await roleManager.CreateAsync(new IdentityRole(Roles.SuperAdmin));

					if (!roleResult.Succeeded) return;
				}
				
				var userResult = await userManager.CreateAsync(user, "Admin@123");
				if (!userResult.Succeeded) return;

				var userRoleResult = await userManager.AddToRoleAsync(user, Roles.SuperAdmin);
				if (!userRoleResult.Succeeded) return;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
		}
    }
}
