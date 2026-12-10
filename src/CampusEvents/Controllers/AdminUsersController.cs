using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace CampusEvents.Controllers;

[Authorize(Policy = RoleNames.CurrentAdministrator)]
public class AdminUsersController : Controller
{
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly ILogger<AdminUsersController> _logger;
	private readonly TimeProvider _clock;

	public AdminUsersController(UserManager<ApplicationUser> userManager, ILogger<AdminUsersController> logger,
		TimeProvider clock)
	{
		_userManager = userManager;
		_logger = logger;
		_clock = clock;
	}

	[HttpGet]
	public async Task<IActionResult> Index()
	{
		var users = await _userManager.Users.AsNoTracking().OrderBy(user => user.Email).ToListAsync();

		var organizers = await _userManager.GetUsersInRoleAsync(RoleNames.Organizer);

		var organizerIds = organizers.Select(user => user.Id).ToHashSet();

		var model = users.Select(user => new AdminUserViewModel
				{
					Id = user.Id, DisplayName = user.DisplayName, Email = user.Email ?? string.Empty,
					IsOrganizer = organizerIds.Contains(user.Id)
				}).ToList();

		return View(model);
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> GrantOrganizer(string id)
	{
		var user = await _userManager.FindByIdAsync(id);

		if (user is null)
		{
			return NotFound();
		}

		if (await _userManager.IsInRoleAsync(user, RoleNames.Organizer))
		{
			Record("OrganizerGrant", user.Id, "AlreadyAssigned");
			TempData["ErrorMessage"] = "This user already has Organizer access.";

			return RedirectToAction(nameof(Index));
		}

		IdentityResult result;
		try
		{
			result = await _userManager.AddToRoleAsync(user, RoleNames.Organizer);
		}
		catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 } sql &&
			sql.Message.Contains("PK_AspNetUserRoles", StringComparison.OrdinalIgnoreCase))
		{
			Record("OrganizerGrant", user.Id, "AlreadyAssigned");
			TempData["ErrorMessage"] = "This user already has Organizer access.";
			return RedirectToAction(nameof(Index));
		}

		if (!result.Succeeded)
		{
			TempData["ErrorMessage"] = "Organizer access could not be granted.";

			return RedirectToAction(nameof(Index));
		}

		TempData["StatusMessage"] = $"Organizer access was granted to {user.DisplayName}.";
		Record("OrganizerGrant", user.Id, "Succeeded");

		return RedirectToAction(nameof(Index));
	}

	[HttpPost]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> RemoveOrganizer(string id)
	{
		var user = await _userManager.FindByIdAsync(id);

		if (user is null)
		{
			return NotFound();
		}

		if (!await _userManager.IsInRoleAsync(user, RoleNames.Organizer))
		{
			Record("OrganizerRemoval", user.Id, "NotAssigned");
			TempData["ErrorMessage"] = "This user does not currently have Organizer access.";

			return RedirectToAction(nameof(Index));
		}

		var result = await _userManager.RemoveFromRoleAsync(user, RoleNames.Organizer);

		if (!result.Succeeded)
		{
			TempData["ErrorMessage"] = "Organizer access could not be removed.";

			return RedirectToAction(nameof(Index));
		}

		TempData["StatusMessage"] = $"Organizer access was removed from {user.DisplayName}.";
		Record("OrganizerRemoval", user.Id, "Succeeded");

		return RedirectToAction(nameof(Index));
	}

	private void Record(string action, string targetId, string outcome) =>
		SecurityEvents.Record(_logger, _clock, HttpContext, _userManager.GetUserId(User), action, "User", targetId, outcome);
}
