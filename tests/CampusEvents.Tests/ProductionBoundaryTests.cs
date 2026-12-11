using System.Collections.Concurrent;
using System.Net;
using System.Text.RegularExpressions;
using CampusEvents.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class ProductionBoundaryTests
{
	private const string Password = "FictionalBoundary7!";
	private const string QueryMarker = "fictional-query-marker";
	private const string CookieMarker = "fictional-cookie-marker";

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task Production_MissingSqlDatabaseReturnsCorrelatedErrorWithoutConnectionMetadata(bool loginPost)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var missingCatalog = "CemsMissing_" + Guid.NewGuid().ToString("N");
		var target = new SqlConnectionStringBuilder(database.ConnectionString)
		{
			InitialCatalog = missingCatalog,
			ConnectTimeout = 3
		};
		var logs = new CaptureLogs();
		using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
		{
			builder.UseEnvironment("Production");
			builder.UseSetting("ApplicationTime:Zone", "UTC");
			builder.UseSetting("ConnectionStrings:DefaultConnection", target.ConnectionString);
			builder.ConfigureLogging(logging => logging.AddProvider(logs));
		});
		using var client = CreateClient(host, "192.0.2.13");
		using var response = loginPost
			? await PostAsync(client, "/Account/Login", new Dictionary<string, string>
			{
				["Email"] = "sql-audit@example.test",
				["Password"] = Password,
				["__RequestVerificationToken"] = await GetTokenAsync(client, "/Account/Login")
			})
			: await client.GetAsync("/Events");
		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		var html = await response.Content.ReadAsStringAsync();
		Assert.Contains("Something went wrong", html);
		var reference = Regex.Match(html, "<code>(?<trace>[^<]+)</code>").Groups["trace"].Value;
		Assert.NotEmpty(reference);
		Assert.Contains(logs.Messages, item => item.Contains("Unexpected request failure") && item.Contains(reference));
		Assert.True(logs.Messages.Any(item => item.Contains($"reference {reference}; cause SqlException; SQL number 4060", StringComparison.Ordinal)),
			"Correlated SQL diagnostic omitted expected error number 4060.");
		Assert.Contains(logs.Messages, item => item.Contains("StatusCode: 500"));
		var captured = string.Join("\n", logs.Messages);
		foreach (var marker in new[] { missingCatalog, target.DataSource, Password, target.ConnectionString, "ClientConnectionId" })
		{
			Assert.DoesNotContain(marker, html, StringComparison.OrdinalIgnoreCase);
			Assert.DoesNotContain(marker, captured, StringComparison.OrdinalIgnoreCase);
		}
	}

	[Fact]
	public async Task Production_LogsBoundedMetadataForOkThrottledAndFaultResponses()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var logs = new CaptureLogs();
		using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
		{
			builder.UseEnvironment("Production");
			builder.UseSetting("ApplicationTime:Zone", "UTC");
			builder.UseSetting("AccountRateLimit:WindowSeconds", "4");
			builder.UseSetting("ConnectionStrings:DefaultConnection", database.ConnectionString);
			builder.ConfigureAppConfiguration((_, configuration) =>
				configuration.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["ConnectionStrings:DefaultConnection"] = database.ConnectionString,
					["ApplicationTime:Zone"] = "UTC",
					["AccountRateLimit:WindowSeconds"] = "4"
				}));
			builder.ConfigureLogging(logging => logging.AddProvider(logs));
			builder.ConfigureTestServices(services =>
			{
				services.AddSingleton<IStartupFilter, TestClientAddressFilter>();
				services.AddControllersWithViews().AddApplicationPart(typeof(ProductionFaultProbeController).Assembly);
			});
		});
		using var client = CreateClient(host, "192.0.2.11");
		using var otherAddress = CreateClient(host, "192.0.2.12");
		using var catalog = await client.GetAsync("/Events?search=" + QueryMarker);
		Assert.Equal(HttpStatusCode.OK, catalog.StatusCode);
		Assert.True(catalog.Headers.TryGetValues("Strict-Transport-Security", out var hsts), "Production HTTPS response omitted HSTS.");
		Assert.Contains("max-age=", Assert.Single(hsts));

		var loginToken = await GetTokenAsync(client, "/Account/Login");
		var loginFields = new Dictionary<string, string>
		{
			["Email"] = "unknown-boundary@example.test",
			["Password"] = Password,
			["__RequestVerificationToken"] = loginToken
		};
		for (var attempt = 0; attempt < 5; attempt++)
		{
			using var allowed = await PostAsync(client, "/Account/Login", loginFields);
			Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
		}
		using var throttled = await PostAsync(client, "/Account/Login", loginFields);
		Assert.Equal(HttpStatusCode.TooManyRequests, throttled.StatusCode);
		Assert.NotNull(throttled.Headers.RetryAfter);
		Assert.Contains("Too many attempts", await throttled.Content.ReadAsStringAsync());
		loginFields["__RequestVerificationToken"] = await GetTokenAsync(otherAddress, "/Account/Login");
		using var unrelated = await PostAsync(otherAddress, "/Account/Login", loginFields);
		Assert.Equal(HttpStatusCode.OK, unrelated.StatusCode);

		var registerToken = await GetTokenAsync(client, "/Account/Register");
		var registrationFields = new Dictionary<string, string>
		{
			["DisplayName"] = "",
			["Email"] = "fictional-creation@example.test",
			["Password"] = Password,
			["ConfirmPassword"] = Password,
			["__RequestVerificationToken"] = registerToken
		};
		for (var attempt = 0; attempt < 5; attempt++)
		{
			using var allowed = await PostAsync(client, "/Account/Register", registrationFields);
			Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
		}
		registrationFields["DisplayName"] = "Fictional Account";
		using var rejected = await PostAsync(client, "/Account/Register", registrationFields);
		Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
		await using (var verify = database.CreateContext())
			Assert.Empty(await verify.Users.ToListAsync());
		var retry = rejected.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(4);
		await Task.Delay(retry + TimeSpan.FromMilliseconds(150));
		using var recovered = await PostAsync(client, "/Account/Register", registrationFields);
		Assert.Equal(HttpStatusCode.Redirect, recovered.StatusCode);

		using var fault = await client.GetAsync("/__test-only/production-fault?marker=" + QueryMarker);
		Assert.Equal(HttpStatusCode.InternalServerError, fault.StatusCode);
		Assert.True(fault.Headers.CacheControl?.NoStore);
		var html = await fault.Content.ReadAsStringAsync();
		Assert.Contains("Something went wrong", html);
		Assert.Contains("Return to Events", html);
		var reference = Regex.Match(html, "<code>(?<trace>[^<]+)</code>").Groups["trace"].Value;
		Assert.NotEmpty(reference);
		var captured = string.Join("\n", logs.Messages);
		Assert.Contains("Unexpected request failure", captured);
		Assert.Contains(reference, captured);
		foreach (var marker in new[]
			{ Password, QueryMarker, CookieMarker, loginToken, registerToken, database.ConnectionString, ProductionFaultProbeController.Marker })
		{
			Assert.DoesNotContain(marker, html, StringComparison.Ordinal);
			Assert.DoesNotContain(marker, captured, StringComparison.Ordinal);
		}
		var httpLogs = logs.Messages.Where(message => message.StartsWith("Microsoft.AspNetCore.HttpLogging.", StringComparison.Ordinal));
		foreach (var (path, method, status) in new[] { ("/Events", "GET", 200), ("/Account/Login", "POST", 429),
			("/__test-only/production-fault", "GET", 500) })
		{
			Assert.Contains(httpLogs, entry => entry.Contains($"Path: {path}") && entry.Contains($"Method: {method}") &&
				entry.Contains($"StatusCode: {status}") && entry.Contains("Duration"));
		}

		var email = registrationFields["Email"];
		using var signedIn = await PostAsync(otherAddress, "/Account/Login", new Dictionary<string, string>
		{
			["Email"] = email,
			["Password"] = Password,
			["__RequestVerificationToken"] = await GetTokenAsync(otherAddress, "/Account/Login")
		});
		Assert.Equal(HttpStatusCode.Redirect, signedIn.StatusCode);
		Assert.Contains(email, await otherAddress.GetStringAsync("/Participant"));
		using var authenticatedFault = await otherAddress.GetAsync("/__test-only/production-fault");
		Assert.Equal(HttpStatusCode.InternalServerError, authenticatedFault.StatusCode);
		var authenticatedHtml = await authenticatedFault.Content.ReadAsStringAsync();
		Assert.Contains("Something went wrong", authenticatedHtml);
		Assert.DoesNotContain(email, authenticatedHtml, StringComparison.OrdinalIgnoreCase);
		Assert.DoesNotContain("__RequestVerificationToken", authenticatedHtml);
	}

	[Fact]
	public void ConfiguredZoneIgnoresHostZoneAndRejectsAmbiguousOrMissingWallTimes()
	{
		var source = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
		source.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo"));
		var campus = new ApplicationTimeProvider(source, TimeZoneInfo.FindSystemTimeZoneById("America/La_Paz"));
		var scheduled = new DateTime(2026, 4, 15, 12, 0, 1);
		Assert.True(scheduled > campus.GetLocalNow().DateTime);
		source.Advance(TimeSpan.FromSeconds(1));
		Assert.Equal(scheduled, campus.GetLocalNow().DateTime);
		source.Advance(TimeSpan.FromSeconds(1));
		Assert.True(scheduled < campus.GetLocalNow().DateTime);
		var dstZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
		Assert.False(ApplicationTimeProvider.IsUnambiguousWallTime(dstZone, new DateTime(2026, 3, 8, 2, 30, 0)));
		Assert.False(ApplicationTimeProvider.IsUnambiguousWallTime(dstZone, new DateTime(2026, 11, 1, 1, 30, 0)));
		Assert.True(ApplicationTimeProvider.IsUnambiguousWallTime(dstZone, new DateTime(2026, 11, 1, 3, 30, 0)));
	}

	private static HttpClient CreateClient(WebApplicationFactory<Program> host, string address)
	{
		var client = host.CreateClient(new WebApplicationFactoryClientOptions
		{
			BaseAddress = new Uri("https://cems.example.test"),
			AllowAutoRedirect = false,
			HandleCookies = true
		});
		client.DefaultRequestHeaders.Add("X-Fixture-Address", address);
		client.DefaultRequestHeaders.Add("Cookie", $"fixture={CookieMarker}");
		return client;
	}

	private static async Task<string> GetTokenAsync(HttpClient client, string path)
	{
		var html = await client.GetStringAsync(path);
		var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
		Assert.True(match.Success);
		return WebUtility.HtmlDecode(match.Groups[1].Value);
	}

	private static async Task<HttpResponseMessage> PostAsync(HttpClient client, string path, Dictionary<string, string> fields)
	{
		using var content = new FormUrlEncodedContent(fields);
		return await client.PostAsync(path, content);
	}

	private sealed class TestClientAddressFilter : IStartupFilter
	{
		public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
		{
			app.Use(async (context, following) =>
			{
				if (IPAddress.TryParse(context.Request.Headers["X-Fixture-Address"], out var address))
					context.Connection.RemoteIpAddress = address;
				await following(context);
			});
			next(app);
		};
	}
}

internal sealed class CaptureLogs : ILoggerProvider
{
	public ConcurrentQueue<string> Messages { get; } = new();
	public ILogger CreateLogger(string categoryName) => new Sink(categoryName, Messages);
	public void Dispose() { }

	private sealed class Sink(string category, ConcurrentQueue<string> messages) : ILogger
	{
		public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
		public bool IsEnabled(LogLevel logLevel) => true;
		public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
			Func<TState, Exception?, string> formatter) =>
			messages.Enqueue($"{category}: {formatter(state, exception)} {exception}");
	}
}

public sealed class ProductionFaultProbeController : Controller
{
	internal const string Marker = "Fixture exception body contains private diagnostic data.";

	[HttpGet("/__test-only/production-fault")]
	public IActionResult Index() => throw new InvalidOperationException(Marker);
}
