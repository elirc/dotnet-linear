using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class Cycle : AuditableEntity
{
    private Cycle() { }

    public Cycle(Guid teamId, string name, DateOnly startsOn, DateOnly endsOn)
    {
        if (endsOn < startsOn)
        {
            throw new DomainException("Cycle end date cannot be before the start date.");
        }

        TeamId = teamId;
        Name = name.Trim();
        StartsOn = startsOn;
        EndsOn = endsOn;
    }

    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateOnly StartsOn { get; private set; }
    public DateOnly EndsOn { get; private set; }
}
