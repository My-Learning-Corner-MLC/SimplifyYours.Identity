namespace IdentityService.Domain.Identity;

public static class Permissions
{
    public const string EventsCreate = "events.create";
    public const string EventsView = "events.view";
    public const string EventsUpdate = "events.update";
    public const string GuestsAdd = "guests.add";
    public const string GuestsView = "guests.view";
    public const string TenantManageUsers = "tenant.manage_users";
    public const string TemplatesView = "templates.view";

    public static IReadOnlyCollection<string> All { get; } = new[]
    {
        EventsCreate,
        EventsView,
        EventsUpdate,
        GuestsAdd,
        GuestsView,
        TenantManageUsers,
        TemplatesView,
    };
}
