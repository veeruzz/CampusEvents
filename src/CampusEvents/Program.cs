using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using CampusEvents.Services;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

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

builder.Services.AddAuthorizationBuilder().AddPolicy(RoleNames.CurrentOrganizer, policy =>
{
	policy.RequireAuthenticatedUser();
	policy.RequireAssertion(async authorization =>
	{
		if (authorization.Resource is not HttpContext request) return false;
		var users = request.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
		var userId = users.GetUserId(authorization.User);
		if (userId is null) return false;
		var organizerRole = users.NormalizeName(RoleNames.Organizer);
		var database = request.RequestServices.GetRequiredService<ApplicationDbContext>();
		return await database.UserRoles.AnyAsync(membership => membership.UserId == userId &&
			database.Roles.Any(role => role.Id == membership.RoleId &&
				role.NormalizedName == organizerRole), request.RequestAborted);
	});
});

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

app.UseHttpLogging();
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();
	var services = scope.ServiceProvider;
	var context = services.GetRequiredService<ApplicationDbContext>();
	await DbInitializer.SeedAsync(context, services.GetRequiredService<TimeProvider>());
	await IdentitySeedData.SeedAsync(services, builder.Configuration);
}

app.Run();

// Allows the existing integration-test project to host the real application.
public partial class Program { }
