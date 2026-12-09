namespace CampusEvents.Services;

public sealed class ApplicationTimeProvider(TimeProvider clock, TimeZoneInfo zone) : TimeProvider
{
	public override DateTimeOffset GetUtcNow() => clock.GetUtcNow();

	public override TimeZoneInfo LocalTimeZone => zone;

	public static bool IsUnambiguousWallTime(TimeZoneInfo zone, DateTime localTime)
	{
		var wallTime = DateTime.SpecifyKind(localTime, DateTimeKind.Unspecified);
		return !zone.IsInvalidTime(wallTime) && !zone.IsAmbiguousTime(wallTime);
	}
}
