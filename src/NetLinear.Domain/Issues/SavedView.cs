using System.Text.Json;
using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class SavedView : AuditableEntity
{
    private SavedView() { }

    public SavedView(Guid ownerId, Guid teamId, string name, JsonDocument filter)
    {
        OwnerId = ownerId;
        TeamId = teamId;
        Name = name.Trim();
        Filter = filter;
    }

    public Guid OwnerId { get; private set; }
    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public JsonDocument Filter { get; private set; } = JsonDocument.Parse("{}");
}
