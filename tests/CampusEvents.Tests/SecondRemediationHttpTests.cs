using System.Net;
using System.Data.Common;
using System.Diagnostics;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CampusEvents.Tests;

public partial class OrganizerEventHttpTests
{
	[Fact]
	public async Task BootstrapTwiceOnMigratedDatabase_EnablesAdministration_AndRevocationDeniesOldCookie()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		string adminId;
		string targetId;
		using (var scope = host.Services.CreateScope())
		{
			var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			var admin = new ApplicationUser { Email = OwnerEmail, UserName = OwnerEmail, DisplayName = "Initial Administrator" };
			var target = new ApplicationUser { Email = ParticipantEmail, UserName = ParticipantEmail, DisplayName = "Participant" };
			Assert.True((await users.CreateAsync(admin, Password)).Succeeded);
			Assert.True((await users.CreateAsync(target, Password)).Succeeded);
			adminId = admin.Id;
			targetId = target.Id;
		}
		for (var run = 0; run < 2; run++)
		{
			await using var scope = host.Services.CreateAsyncScope();
			await ProductionBootstrap.RunAsync(scope.ServiceProvider, adminId);
		}
		await using (var scope = host.Services.CreateAsyncScope())
			await Assert.ThrowsAsync<InvalidOperationException>(() =>
				ProductionBootstrap.RunAsync(scope.ServiceProvider, targetId));

		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		var grantToken = await FormTokenAsync(browser, "/AdminUsers");
		var fields = new Dictionary<string, string> { ["__RequestVerificationToken"] = grantToken };
		var grantPath = $"/AdminUsers/GrantOrganizer/{targetId}";
		using var grant = await SendFormAsync(browser, grantPath, fields);
		Assert.Equal("/AdminUsers", Location(grant).AbsolutePath);

		await using (var context = database.CreateContext())
		{
			Assert.Equal(2, await context.Roles.CountAsync());
			Assert.Equal(2, await context.UserRoles.CountAsync());
			Assert.Equal(1, await context.UserRoles.Where(row => row.UserId == adminId).ExecuteDeleteAsync());
		}
		using var deniedGet = await browser.GetAsync("/AdminUsers");
		Assert.Equal("/Account/AccessDenied", Location(deniedGet).AbsolutePath);
		using var deniedPost = await SendFormAsync(browser, $"/AdminUsers/RemoveOrganizer/{targetId}", fields);
		Assert.Equal("/Account/AccessDenied", Location(deniedPost).AbsolutePath);
		Assert.Equal(HttpStatusCode.OK, (await browser.GetAsync("/Participant")).StatusCode);
		using var fresh = Browser(host);
		await SignInAsync(fresh, OwnerEmail);
		Assert.Equal("/Account/AccessDenied", Location(await fresh.GetAsync("/AdminUsers")).AbsolutePath);
		await using var verify = database.CreateContext();
		Assert.Equal(targetId, (await verify.UserRoles.SingleAsync()).UserId);
	}

	[Fact]
	public async Task BootstrapHoldsExclusiveSqlLockWhileReadingUsers()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var armed = false;
		var observed = false;
		var boundary = new SqlBoundary("FROM [AspNetUsers]", async () =>
		{
			if (!armed || observed) return;
			await using var connection = new SqlConnection(database.ConnectionString);
			await connection.OpenAsync();
			await using var probe = new SqlCommand(
				"SELECT APPLOCK_TEST('public', 'Cems.ProductionBootstrap', 'Shared', 'Session')", connection);
			Assert.Equal(0, await probe.ExecuteScalarAsync());
			observed = true;
		});
		using var host = CreateHost(database, FixedClock(), boundary);
		var (owner, _) = await AccountsAsync(host);
		await using var scope = host.Services.CreateAsyncScope();
		armed = true;
		await ProductionBootstrap.RunAsync(scope.ServiceProvider, owner);
		Assert.True(observed, "The bootstrap user lookup was not observed.");
	}

	[Fact]
	public async Task BootstrapCommandRefusesDevelopment()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		string id;
		await using (var scope = host.Services.CreateAsyncScope())
		{
			var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			var account = new ApplicationUser { UserName = OwnerEmail, Email = OwnerEmail, DisplayName = "Classroom administrator" };
			Assert.True((await users.CreateAsync(account, Password)).Succeeded);
			id = account.Id;
		}

		var start = new ProcessStartInfo("dotnet")
		{
			UseShellExecute = false,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true
		};
		start.ArgumentList.Add(typeof(Program).Assembly.Location);
		start.ArgumentList.Add("--bootstrap-administrator");
		start.Environment["DOTNET_ENVIRONMENT"] = "Development";
		start.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
		start.Environment["ApplicationTime__Zone"] = "UTC";
		start.Environment["ConnectionStrings__DefaultConnection"] = database.ConnectionString;
		start.Environment["Bootstrap__AdministratorUserId"] = id;
		using var process = Process.Start(start)!;
		var output = process.StandardOutput.ReadToEndAsync();
		var error = process.StandardError.ReadToEndAsync();
		try
		{
			using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
			await process.WaitForExitAsync(timeout.Token);
		}
		finally
		{
			if (!process.HasExited)
			{
				process.Kill();
				await process.WaitForExitAsync();
			}
		}
		Assert.Contains("Bootstrap requires Production.", await output + await error);
		Assert.NotEqual(0, process.ExitCode);
		await using var verify = database.CreateContext();
		Assert.Empty(await verify.UserRoles.ToListAsync());
	}

	[Fact]
	public async Task AuthenticationChallengeForRegistrationPost_ReturnsToDetailsWithoutRepeatingWrite()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var (owner, _) = await AccountsAsync(host);
		var id = await EventAsync(database, await CategoryAsync(database), owner, "Workshop", EventStatus.Published);
		using var browser = Browser(host);
		using var challenged = await SendFormAsync(browser, $"/Registrations/Register/{id}", new());
		var login = Location(challenged);
		var details = $"/Events/Details/{id}";
		Assert.Equal(details, QueryHelpers.ParseQuery(login.Query)["ReturnUrl"].ToString());
		var token = await FormTokenAsync(browser, login.PathAndQuery);
		using var signedIn = await SendFormAsync(browser, "/Account/Login", new()
		{
			["Email"] = ParticipantEmail, ["Password"] = Password,
			["ReturnUrl"] = details, ["__RequestVerificationToken"] = token
		});
		Assert.Equal(details, Location(signedIn).AbsolutePath);
		using var page = await browser.GetAsync(details);
		Assert.Equal(HttpStatusCode.OK, page.StatusCode);
		await using var verify = database.CreateContext();
		Assert.Empty(await verify.Registrations.ToListAsync());
	}

	[Theory]
	[InlineData("/no-such-page", HttpStatusCode.NotFound, "Page not found")]
	[InlineData("/Registrations/Register/1", HttpStatusCode.MethodNotAllowed, "Action not available")]
	[InlineData("/Events/Publish/1", HttpStatusCode.MethodNotAllowed, "Action not available")]
	public async Task ErrorPagesPreserveTransportStatus(string path, HttpStatusCode expected, string heading)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		using var browser = Browser(host);
		using var response = await browser.GetAsync(path);
		Assert.Equal(expected, response.StatusCode);
		Assert.Contains(heading, await response.Content.ReadAsStringAsync());
		if (expected == HttpStatusCode.MethodNotAllowed)
			Assert.Contains("POST", response.Content.Headers.Allow);
		Assert.Contains("frame-ancestors 'none'", Assert.Single(response.Headers.GetValues("Content-Security-Policy")));
		Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
		Assert.Equal("strict-origin-when-cross-origin", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
	}

	[Fact]
	public async Task MineShowsOnlyOwnRegistrations()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var (owner, other) = await AccountsAsync(host);
		var category = await CategoryAsync(database);
		var ownEvent = await EventAsync(database, category, owner, "Visible enrollment", EventStatus.Published);
		var foreignEvent = await EventAsync(database, category, owner, "Private enrollment", EventStatus.Published);
		await using (var context = database.CreateContext())
		{
			context.Registrations.AddRange(
				new Registration { UserId = owner, EventId = ownEvent },
				new Registration { UserId = other, EventId = foreignEvent });
			await context.SaveChangesAsync();
		}
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		var html = await browser.GetStringAsync("/Registrations/Mine");
		Assert.Contains("Visible enrollment", html);
		Assert.DoesNotContain("Private enrollment", html);
	}

	[Theory]
	[InlineData("/AdminUsers/GrantOrganizer/none")]
	[InlineData("/AdminUsers/RemoveOrganizer/none")]
	[InlineData("/AdminCategories/Create")]
	[InlineData("/AdminCategories/Edit/1")]
	[InlineData("/AdminCategories/DeleteConfirmed/1")]
	public async Task AdminMutationsWithoutAntiforgeryAreRefused(string path)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await AccountsAsync(host);
		await GrantAdministratorAsync(host, OwnerEmail);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		using var result = await SendFormAsync(browser, path, new());
		Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
		Assert.Contains("Request not accepted", await result.Content.ReadAsStringAsync());
	}

	[Fact]
	public async Task AdminRowsAreOrderedAndUnsupportedSizeIsBadRequest()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var (owner, _) = await AccountsAsync(host);
		await GrantAdministratorAsync(host, OwnerEmail);
		var category = await CategoryAsync(database);
		await EventAsync(database, category, owner, "First by event ID", EventStatus.Published);
		await EventAsync(database, category, owner, "Second by event ID", EventStatus.Draft);
		var earlier = await EventAsync(database, category, owner, "Earlier despite its ID", EventStatus.Published);
		await using (var context = database.CreateContext())
			await context.Events.Where(item => item.Id == earlier).ExecuteUpdateAsync(update =>
				update.SetProperty(item => item.StartDateTime, new DateTime(2026, 4, 30, 10, 0, 0)));
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		var html = await browser.GetStringAsync("/Admin/Events");
		Assert.Contains("First by event ID", html);
		Assert.Contains("Second by event ID", html);
		Assert.Contains("Earlier despite its ID", html);
		Assert.True(html.IndexOf("Earlier despite its ID", StringComparison.Ordinal) <
			html.IndexOf("First by event ID", StringComparison.Ordinal), "Admin event start-time order changed.");
		Assert.True(html.IndexOf("First by event ID", StringComparison.Ordinal) <
			html.IndexOf("Second by event ID", StringComparison.Ordinal), "Admin event ID tie-break order changed.");
		using var invalid = await browser.GetAsync("/Admin/Events?pageSize=12");
		Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
	}

	[Fact]
	public async Task OrganizerCancellationConfirmationDoesNotWrite()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var (owner, other) = await AccountsAsync(host);
		var category = await CategoryAsync(database);
		var id = await EventAsync(database, category, owner, "Confirm this Workshop", EventStatus.Published);
		var foreign = await EventAsync(database, category, other, "Other Workshop", EventStatus.Published);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		var list = await browser.GetStringAsync("/Events/Manage");
		Assert.Contains($"/Events/ConfirmCancellation/{id}", list);
		var token = await FormTokenAsync(browser, $"/Events/ConfirmCancellation/{id}");
		Assert.Equal(EventStatus.Published, (await ReadEventAsync(database, id)).Status);
		using var denied = await browser.GetAsync($"/Events/ConfirmCancellation/{foreign}");
		Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
		using var confirmation = await SendFormAsync(browser, $"/Events/Cancel/{id}", new() { ["__RequestVerificationToken"] = token });
		Assert.Equal("/Events/Manage", Location(confirmation).AbsolutePath);
		Assert.Equal(EventStatus.Cancelled, (await ReadEventAsync(database, id)).Status);
	}

	private sealed class SqlBoundary(string commandFragment, Func<Task> callback) : DbCommandInterceptor
	{
		public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
			DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
			CancellationToken cancellationToken = default)
		{
			if (command.CommandText.Contains(commandFragment, StringComparison.Ordinal)) await callback();
			return result;
		}
	}

	[Fact]
	public async Task EventEditWithConcurrentCategoryRemovalPreservesOriginalEvent()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var originalCategory = await CategoryAsync(database);
		await using var writer = database.CreateContext();
		var replacement = new Category { Name = "Disposable replacement" };
		writer.Categories.Add(replacement);
		await writer.SaveChangesAsync();
		var boundary = new SqlBoundary("UPDATE [Events]", async () =>
		{
			Assert.Equal(1, await writer.Categories.Where(row => row.Id == replacement.Id).ExecuteDeleteAsync());
		});
		using var host = CreateHost(database, FixedClock(), boundary);
		var (owner, _) = await AccountsAsync(host);
		var id = await EventAsync(database, originalCategory, owner, "Original title", EventStatus.Draft);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		var path = $"/Events/Edit/{id}";
		var fields = ValidFields(replacement.Id, await FormTokenAsync(browser, path));
		using var response = await SendFormAsync(browser, path, fields);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains("still available", await response.Content.ReadAsStringAsync());
		var persisted = await ReadEventAsync(database, id);
		Assert.Equal(originalCategory, persisted.CategoryId);
		Assert.Equal("Original title", persisted.Title);
		Assert.False(await writer.Categories.AnyAsync(row => row.Id == replacement.Id));
	}

	[Fact]
	public async Task AdministratorCannotConfirmCancellationOfFutureDraft()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		var (owner, _) = await AccountsAsync(host);
		await GrantAdministratorAsync(host, OwnerEmail);
		var category = await CategoryAsync(database);
		var id = await EventAsync(database, category, owner, "Future draft", EventStatus.Draft);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		using var response = await browser.GetAsync($"/Admin/ConfirmCancellation/{id}?page=2&pageSize=25");

		Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
		Assert.Equal("/Admin/Events", Location(response).AbsolutePath);
		Assert.Equal("2", QueryHelpers.ParseQuery(Location(response).Query)["page"].ToString());
		Assert.Equal(EventStatus.Draft, (await ReadEventAsync(database, id)).Status);
	}

	[Theory]
	[InlineData("Title", 200)]
	[InlineData("Location", 200)]
	[InlineData("Description", 4000)]
	public async Task EventFormEnforcesLengthBoundaryAndAssociatesValidation(string field, int maximum)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock());
		await AccountsAsync(host);
		var category = await CategoryAsync(database);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		const string path = "/Events/Create";
		var form = await browser.GetStringAsync(path);
		Assert.DoesNotContain("validation-summary", form);
		Assert.DoesNotContain("aria-invalid=\"true\"", form);
		var fields = ValidFields(category, await FormTokenAsync(browser, path));
		fields[field] = new string('x', maximum + 1);
		using var invalid = await SendFormAsync(browser, path, fields);
		Assert.Equal(HttpStatusCode.OK, invalid.StatusCode);
		var html = await invalid.Content.ReadAsStringAsync();
		Assert.Contains("aria-invalid=\"true\"", html);
		Assert.Contains($"aria-describedby=\"{field}-error\"", html);
		Assert.Contains($"id=\"{field}-error\"", html);
		Assert.DoesNotContain("style=\"display:none\"", html);
		await using var query = database.CreateContext();
		Assert.False(await query.Events.AnyAsync());

		fields[field] = new string('x', maximum);
		using var accepted = await SendFormAsync(browser, path, fields);
		Assert.Equal(HttpStatusCode.Redirect, accepted.StatusCode);
		Assert.Equal(1, await query.Events.CountAsync());
	}

	[Fact]
	public async Task CategoryDeletedBetweenEditReadAndSaveReturnsNotFound()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var category = await CategoryAsync(database);
		var raced = false;
		var boundary = new SqlBoundary("UPDATE [Categories]", async () =>
		{
			await using var writer = database.CreateContext();
			Assert.Equal(1, await writer.Categories.Where(row => row.Id == category).ExecuteDeleteAsync());
			raced = true;
		});
		using var host = CreateHost(database, FixedClock(), boundary);
		await AccountsAsync(host);
		await GrantAdministratorAsync(host, OwnerEmail);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		var path = $"/AdminCategories/Edit/{category}";
		var token = await FormTokenAsync(browser, path);

		using var response = await SendFormAsync(browser, path,
			new() { ["Name"] = "Renamed Category", ["__RequestVerificationToken"] = token });

		Assert.True(raced);
		Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
		await using var verify = database.CreateContext();
		Assert.False(await verify.Categories.AnyAsync(row => row.Id == category || row.Name == "Renamed Category"));
		Assert.False(await verify.Events.AnyAsync(row => row.CategoryId == category));
	}

	[Fact]
	public async Task UnknownAccountStillPerformsPasswordHashVerification()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var hasher = new CountingPasswordHasher();
		using var host = CreateHost(database, FixedClock()).WithWebHostBuilder(builder =>
			builder.ConfigureServices(services => services.AddSingleton<IPasswordHasher<ApplicationUser>>(hasher)));
		using var browser = Browser(host);
		using var response = await SendFormAsync(browser, "/Account/Login", new()
		{
			["Email"] = "nonexistent@example.test",
			["Password"] = Password,
			["__RequestVerificationToken"] = await FormTokenAsync(browser, "/Account/Login")
		});

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		Assert.Contains("Invalid login attempt.", await response.Content.ReadAsStringAsync());
		Assert.Equal(1, hasher.Verifications);
	}

	[Fact]
	public async Task LoginRejectsEmailBeyondIdentityLimitBeforeLookup()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		using var host = CreateHost(database, FixedClock(), new SqlBoundary("FROM [AspNetUsers]", () =>
			throw new InvalidOperationException("Invalid Login input reached the Identity lookup.")));
		using var browser = Browser(host);
		using var response = await SendFormAsync(browser, "/Account/Login", new()
		{
			["Email"] = new string('x', 246) + "@example.test",
			["Password"] = Password,
			["__RequestVerificationToken"] = await FormTokenAsync(browser, "/Account/Login")
		});

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		var html = await response.Content.ReadAsStringAsync();
		Assert.Contains("maximum length of 256", html);
		Assert.Contains("aria-invalid=\"true\"", html);
	}

	private sealed class CountingPasswordHasher : PasswordHasher<ApplicationUser>
	{
		public int Verifications { get; private set; }

		public override PasswordVerificationResult VerifyHashedPassword(ApplicationUser user, string hashedPassword, string providedPassword)
		{
			Verifications++;
			return base.VerifyHashedPassword(user, hashedPassword, providedPassword);
		}
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task SimultaneousAdministrativeWritesReturnControlledResponses(bool grant)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var armed = false;
		var arrivals = 0;
		var both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		var gate = new SqlBoundary(grant ? "INSERT INTO [AspNetUserRoles]" : "DELETE FROM [Categories]", async () =>
		{
			if (!armed) return;
			if (Interlocked.Increment(ref arrivals) == 2) both.TrySetResult();
			await both.Task.WaitAsync(TimeSpan.FromSeconds(20));
		});
		using var host = CreateHost(database, FixedClock(), gate);
		await AccountsAsync(host);
		await GrantAdministratorAsync(host, OwnerEmail);
		var category = await CategoryAsync(database);
		await using var query = database.CreateContext();
		var target = await query.Users.SingleAsync(item => item.Email == ParticipantEmail);
		var path = grant ? $"/AdminUsers/GrantOrganizer/{target.Id}" : $"/AdminCategories/DeleteConfirmed/{category}";
		var tokenPath = grant ? "/AdminUsers" : $"/AdminCategories/Delete/{category}";
		using var first = Browser(host);
		using var second = Browser(host);
		await SignInAsync(first, OwnerEmail);
		await SignInAsync(second, OwnerEmail);
		var tokenA = await FormTokenAsync(first, tokenPath);
		var tokenB = await FormTokenAsync(second, tokenPath);
		armed = true;
		var responses = await Task.WhenAll(
			SendFormAsync(first, path, new() { ["__RequestVerificationToken"] = tokenA }),
			SendFormAsync(second, path, new() { ["__RequestVerificationToken"] = tokenB }));
		foreach (var response in responses)
		{
			using (response)
				Assert.Equal(grant ? "/AdminUsers" : "/AdminCategories", Location(response).AbsolutePath);
		}
		Assert.Equal(2, arrivals);
		if (grant)
			Assert.Equal(1, await query.UserRoles.CountAsync(row => row.UserId == target.Id));
		else
			Assert.False(await query.Categories.AnyAsync(row => row.Id == category));
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task CategoryForeignKeyRaceReturnsControlledResponse(bool deleteWins)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var category = await CategoryAsync(database);
		string owner = "";
		var boundary = new SqlBoundary(deleteWins ? "INSERT INTO [Events]" : "DELETE FROM [Categories]", async () =>
		{
			if (deleteWins)
			{
				await using var context = database.CreateContext();
				Assert.Equal(1, await context.Categories.Where(row => row.Id == category).ExecuteDeleteAsync());
			}
			else await EventAsync(database, category, owner, "Concurrent Event", EventStatus.Draft);
		});
		using var host = CreateHost(database, FixedClock(), boundary);
		(owner, _) = await AccountsAsync(host);
		await GrantAdministratorAsync(host, OwnerEmail);
		using var browser = Browser(host);
		await SignInAsync(browser, OwnerEmail);
		if (deleteWins)
		{
			var fields = ValidFields(category, await FormTokenAsync(browser, "/Events/Create"));
			using var result = await SendFormAsync(browser, "/Events/Create", fields);
			Assert.Equal(HttpStatusCode.OK, result.StatusCode);
			Assert.Contains("still available", await result.Content.ReadAsStringAsync());
		}
		else
		{
			var token = await FormTokenAsync(browser, $"/AdminCategories/Delete/{category}");
			using var result = await SendFormAsync(browser, $"/AdminCategories/DeleteConfirmed/{category}",
				new() { ["__RequestVerificationToken"] = token });
			Assert.Equal("/AdminCategories", Location(result).AbsolutePath);
			Assert.Contains("is in use", await browser.GetStringAsync("/AdminCategories"));
		}
		await using var verify = database.CreateContext();
		Assert.Equal(deleteWins ? 0 : 1, await verify.Events.CountAsync());
	}
}
