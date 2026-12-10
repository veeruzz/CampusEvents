namespace CampusEvents.ViewModels;

public sealed record EventCancellationViewModel(int Id, string Title, bool IsAdministrator,
	int? Page = null, int? PageSize = null);
