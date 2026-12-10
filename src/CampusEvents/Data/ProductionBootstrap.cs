using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

public static class ProductionBootstrap
{
	public static async Task RunAsync(IServiceProvider services, string userId)
	{
		var database = services.GetRequiredService<ApplicationDbContext>();
		var users = services.GetRequiredService<UserManager<ApplicationUser>>();
		var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
		await using var transaction = await database.Database.BeginTransactionAsync();
		await database.Database.ExecuteSqlRawAsync("""
			DECLARE @result int;
			EXEC @result = sys.sp_getapplock @Resource = N'Cems.ProductionBootstrap',
				@LockMode = N'Exclusive', @LockOwner = N'Transaction', @LockTimeout = 10000;
			IF @result < 0 THROW 51000, 'Unable to acquire the CEMS bootstrap lock.', 1;
			""");

		var user = await users.FindByIdAsync(userId);
		if (user is null || !await users.HasPasswordAsync(user))
			throw new InvalidOperationException("Select an existing, operator-verified user with a password.");

		foreach (var role in new[] { RoleNames.Organizer, RoleNames.Administrator })
		{
			if (!await roles.RoleExistsAsync(role))
				RequireSuccess(await roles.CreateAsync(new IdentityRole(role)));
		}
		if (!await users.IsInRoleAsync(user, RoleNames.Administrator))
		{
			var admin = await roles.FindByNameAsync(RoleNames.Administrator);
			if (await database.UserRoles.AnyAsync(membership => membership.RoleId == admin!.Id))
				throw new InvalidOperationException("An Administrator already exists. Bootstrap cannot promote another account.");
			RequireSuccess(await users.AddToRoleAsync(user, RoleNames.Administrator));
		}
		await transaction.CommitAsync();
	}

	private static void RequireSuccess(IdentityResult result)
	{
		if (!result.Succeeded)
			throw new InvalidOperationException("Production Identity bootstrap did not complete.");
	}
}
