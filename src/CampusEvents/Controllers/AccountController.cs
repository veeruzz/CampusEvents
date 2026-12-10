using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Controllers;

public class AccountController : Controller
{
	private static readonly ApplicationUser TimingUser = new();
	private static readonly Lazy<string> TimingHash = new(() => new PasswordHasher<ApplicationUser>()
		.HashPassword(TimingUser, Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32))));
	private readonly UserManager<ApplicationUser> _userManager;
	private readonly SignInManager<ApplicationUser> _signInManager;

	public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
	{
		_userManager = userManager;
		_signInManager = signInManager;
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult Register()
	{
		return View();
	}

	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting("account-post")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Register(RegisterViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var user = new ApplicationUser
		{
			UserName = model.Email,
			Email = model.Email,
			DisplayName = model.DisplayName
		};

		IdentityResult result;
		try
		{
			result = await _userManager.CreateAsync(user, model.Password);
		}
		catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
		{
			// Another request can insert the normalized username after Identity's precheck.
			if (await _userManager.FindByNameAsync(model.Email) is null) throw;
			result = IdentityResult.Failed(_userManager.ErrorDescriber.DuplicateUserName(model.Email));
		}

		if (result.Succeeded)
		{
			TempData["AccountNotice"] = "Account created. Sign in to continue.";
			return RedirectToAction("Index", "Events");
		}

		foreach (var error in result.Errors)
		{
			ModelState.AddModelError(string.Empty, error.Description);
		}

		return View(model);
	}

	[HttpGet]
	[AllowAnonymous]
	public IActionResult Login(string? returnUrl = null)
	{
		return View(new LoginViewModel
		{
			ReturnUrl = returnUrl
		});
	}

	[HttpPost]
	[AllowAnonymous]
	[EnableRateLimiting("account-post")]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Login(LoginViewModel model)
	{
		if (!ModelState.IsValid)
		{
			return View(model);
		}

		var user = await _userManager.FindByNameAsync(model.Email);
		var result = Microsoft.AspNetCore.Identity.SignInResult.Failed;
		if (user is null)
			_ = new PasswordHasher<ApplicationUser>().VerifyHashedPassword(TimingUser, TimingHash.Value, model.Password);
		else
			result = await _signInManager.PasswordSignInAsync(user, model.Password, false, false);

		if (result.Succeeded)
		{
			if (Url.IsLocalUrl(model.ReturnUrl))
			{
				return LocalRedirect(model.ReturnUrl);
			}

			return RedirectToAction("Index", "Events");
		}

		ModelState.AddModelError(string.Empty, "Invalid login attempt.");

		return View(model);
	}

	[HttpPost]
	[Authorize]
	[ValidateAntiForgeryToken]
	public async Task<IActionResult> Logout()
	{
		await _signInManager.SignOutAsync();

		return RedirectToAction("Index", "Events");
	}

	[HttpGet]
	[Authorize]
	public IActionResult AccessDenied()
	{
		Response.StatusCode = StatusCodes.Status403Forbidden;
		return View();
	}
}
