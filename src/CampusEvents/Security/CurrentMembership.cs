using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusEvents.Security;

public static class CurrentMembership
{
	public static async Task<bool> HasRoleAsync(HttpContext request, ClaimsPrincipal principal, string role)
	{
		if (principal.Identity?.IsAuthenticated != true) return false;
		var users = request.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
		var userId = users.GetUserId(principal);
		if (userId is null) return false;
		var normalizedRole = users.NormalizeName(role);
		var database = request.RequestServices.GetRequiredService<ApplicationDbContext>();
		return await database.UserRoles.AnyAsync(membership => membership.UserId == userId &&
			database.Roles.Any(candidate => candidate.Id == membership.RoleId && candidate.NormalizedName == normalizedRole),
			request.RequestAborted);
	}
}
