using NetLinear.Domain.Common;

namespace NetLinear.Domain.Organizations;

public sealed class User : AuditableEntity
{
    private User() { }

    public User(string email, string displayName)
    {
        Email = email.Trim().ToLowerInvariant();
        DisplayName = displayName.Trim();
    }

    public string Email { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;
    public string? AvatarUrl { get; private set; }
    public bool EmailNotificationsEnabled { get; private set; } = true;
    public bool InAppNotificationsEnabled { get; private set; } = true;
}
