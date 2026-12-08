using CampusEvents.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class DbInitializerTests
{
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public async Task Seed_AddsWorkshopOnceAndPreservesExistingSamples(bool hasOriginalSamples)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 12, 0, 0, TimeSpan.Zero));
		const string workshopTitle = "Study Skills Workshop";
		var originalSamples = new Dictionary<int, DateTime>();
		if (hasOriginalSamples)
		{
			await using var arrange = database.CreateContext();
			await DbInitializer.SeedAsync(arrange, clock);
			await arrange.Events.Where(item => item.Title == workshopTitle).ExecuteDeleteAsync();
			originalSamples = await arrange.Events.ToDictionaryAsync(item => item.Id, item => item.StartDateTime);
			Assert.Equal(5, originalSamples.Count);
			clock.Advance(TimeSpan.FromDays(1));
		}

		await using (var firstRun = database.CreateContext())
		{
			await DbInitializer.SeedAsync(firstRun, clock);
		}

		clock.Advance(TimeSpan.FromDays(1));
		await using (var restart = database.CreateContext())
		{
			await DbInitializer.SeedAsync(restart, clock);
		}

		await using var verify = database.CreateContext();
		var events = await verify.Events.AsNoTracking().ToListAsync();
		Assert.Equal(6, events.Count);
		Assert.Equal(6, events.Select(item => item.Title).Distinct().Count());
		var workshop = Assert.Single(events, item => item.Title == workshopTitle);
		Assert.Equal(clock.GetLocalNow().Date.AddDays(59).AddHours(16), workshop.StartDateTime);
		Assert.Equal(TimeSpan.FromHours(1), workshop.EndDateTime - workshop.StartDateTime);
		Assert.Equal(40, workshop.Capacity);
		foreach (var sample in originalSamples)
		{
			Assert.Equal(sample.Value, Assert.Single(events, item => item.Id == sample.Key).StartDateTime);
		}
	}
}
