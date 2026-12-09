using CampusEvents.Models;

namespace CampusEvents.ViewModels;

// Page-level retrieval state; no role or ownership claims are taken from the browser.
public sealed record AdminEventRow(
	int Id, string Title, string OrganizerName, string CategoryName, EventStatus Status,
	string Location, DateTime StartDateTime, int CurrentRegistrationCount);

public class AdminEventsViewModel
{
	public IReadOnlyList<AdminEventRow> Events { get; set; } = Array.Empty<AdminEventRow>();
	public int TotalCount { get; set; }
	public int CurrentPage { get; set; } = 1;
	public int PageSize { get; set; } = 10;
	public int TotalPages { get; set; }
	public IReadOnlyList<int> PageSizeOptions { get; set; } = new[] { 10, 25, 50 };
}
