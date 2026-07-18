using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class Label : AuditableEntity
{
    private Label() { }

    public Label(Guid teamId, string name, string color)
    {
        TeamId = teamId;
        Name = name.Trim();
        Color = color.Trim();
    }

    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Color { get; private set; } = "#6B7280";
}
