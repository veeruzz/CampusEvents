using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.Services;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var bootstrap = args.Contains("--bootstrap-administrator", StringComparer.Ordinal);
var builder = WebApplication.CreateBuilder(args.Where(argument => argument != "--bootstrap-administrator").ToArray());

builder.Services.AddControllersWithViews();
var zoneId = builder.Configuration["ApplicationTime:Zone"];
if (string.IsNullOrWhiteSpace(zoneId) && builder.Environment.IsProduction())
	throw new InvalidOperationException("Configure ApplicationTime:Zone before starting Production.");
var zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId ?? "UTC");
builder.Services.AddSingleton<TimeProvider>(new ApplicationTimeProvider(TimeProvider.System, zone));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	options.User.RequireUniqueEmail = true;
	options.Password.RequiredLength = 8;
	options.Password.RequireDigit = true;
	options.Password.RequireLowercase = true;
	options.Password.RequireUppercase = true;
	options.Password.RequireNonAlphanumeric = false;
	options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthorizationBuilder()
	.AddPolicy(RoleNames.CurrentOrganizer, policy => policy.RequireAuthenticatedUser()
		.RequireAssertion(context => context.Resource is HttpContext request
			? CurrentMembership.HasRoleAsync(request, context.User, RoleNames.Organizer) : Task.FromResult(false)))
	.AddPolicy(RoleNames.CurrentAdministrator, policy => policy.RequireAuthenticatedUser()
		.RequireAssertion(context => context.Resource is HttpContext request
			? CurrentMembership.HasRoleAsync(request, context.User, RoleNames.Administrator) : Task.FromResult(false)));

builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Account/Login";
	options.AccessDeniedPath = "/Account/AccessDenied";
	options.Cookie.HttpOnly = true;
	options.Cookie.SameSite = SameSiteMode.Lax;
	options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
		? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
	options.ExpireTimeSpan = TimeSpan.FromHours(8);
	options.SlidingExpiration = false;
	options.Events.OnRedirectToLogin = context =>
	{
		if (!HttpMethods.IsGet(context.Request.Method) && !HttpMethods.IsHead(context.Request.Method))
		{
			var route = context.Request.RouteValues;
			var destination = route["controller"] as string == "Registrations" &&
				route["action"] as string == "Register" && int.TryParse(route["id"]?.ToString(), out var id)
				? $"{context.Request.PathBase}/Events/Details/{id}" : $"{context.Request.PathBase}/Events";
			context.Response.Redirect(Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(
				$"{context.Request.PathBase}{options.LoginPath}", options.ReturnUrlParameter, destination));
		}
		else context.Response.Redirect(context.RedirectUri);
		return Task.CompletedTask;
	};
});

builder.Services.AddScoped<RegistrationService>();

var rateWindow = TimeSpan.FromSeconds(builder.Configuration.GetValue("AccountRateLimit:WindowSeconds", 60));
if (rateWindow <= TimeSpan.Zero)
	throw new InvalidOperationException("AccountRateLimit:WindowSeconds must be positive.");

builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
	options.AddPolicy("account-post", context =>
	{
		var action = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>()?.ActionName;
		var client = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
		return RateLimitPartition.GetFixedWindowLimiter((action, client), _ => new FixedWindowRateLimiterOptions
		{
			PermitLimit = 5,
			Window = rateWindow,
			QueueLimit = 0,
			AutoReplenishment = true
		});
	});
	options.OnRejected = async (context, cancellationToken) =>
	{
		var response = context.HttpContext.Response;
		response.ContentType = "text/plain; charset=utf-8";
		if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
			response.Headers.RetryAfter = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds))
				.ToString(System.Globalization.CultureInfo.InvariantCulture);
		await response.WriteAsync("Too many attempts. Please try again later.", cancellationToken);
	};
});

builder.Services.AddHttpLogging(options =>
{
	options.LoggingFields = HttpLoggingFields.RequestMethod | HttpLoggingFields.RequestPath |
		HttpLoggingFields.ResponseStatusCode | HttpLoggingFields.Duration;
	options.CombineLogs = true;
});

var app = builder.Build();

if (bootstrap)
{
	if (!app.Environment.IsProduction()) throw new InvalidOperationException("Bootstrap requires Production.");
	var userId = builder.Configuration["Bootstrap:AdministratorUserId"];
	if (string.IsNullOrWhiteSpace(userId)) throw new InvalidOperationException("Set Bootstrap__AdministratorUserId.");
	await using (var scope = app.Services.CreateAsyncScope())
		await ProductionBootstrap.RunAsync(scope.ServiceProvider, userId);
	Console.WriteLine("Production Identity bootstrap completed.");
	await app.DisposeAsync();
	return;
}

app.Use(async (context, next) =>
{
	context.Response.Headers["Content-Security-Policy"] =
		"default-src 'self'; object-src 'none'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'";
	context.Response.Headers["X-Content-Type-Options"] = "nosniff";
	context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
	await next();
});

app.UseHttpLogging();
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.MapFallback("/Registrations/Register/{id?}", RejectUnsupportedCommandMethod);
app.MapFallback("/Events/Publish/{id?}", RejectUnsupportedCommandMethod);

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();
	var services = scope.ServiceProvider;
	var context = services.GetRequiredService<ApplicationDbContext>();
	await DbInitializer.SeedAsync(context, services.GetRequiredService<TimeProvider>());
	await IdentitySeedData.SeedAsync(services, builder.Configuration);
}

app.Run();

// Conventional MVC routing can leave a verb mismatch unmatched. These fallbacks
// run after the protected POST endpoints and give their command URLs an Allow header.
static Task RejectUnsupportedCommandMethod(HttpContext context)
{
	context.Response.Headers.Allow = HttpMethods.Post;
	context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
	return Task.CompletedTask;
}

// Allows the existing integration-test project to host the real application.
public partial class Program { }
