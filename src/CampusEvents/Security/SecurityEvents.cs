namespace CampusEvents.Security;

internal static class SecurityEvents
{
	public static void Record(ILogger logger, TimeProvider clock, HttpContext context,
		string? actorId, string action, string targetType, object targetId, string outcome)
	{
		logger.LogInformation(
			"Security action {Action} by {ActorId} on {TargetType}/{TargetId}: {Outcome}; trace {TraceId}; at {OccurredAtUtc}",
			action, actorId, targetType, targetId, outcome, context.TraceIdentifier, clock.GetUtcNow());
	}
}
