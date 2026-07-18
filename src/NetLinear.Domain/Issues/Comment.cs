using NetLinear.Domain.Common;

namespace NetLinear.Domain.Issues;

public sealed class Comment : AuditableEntity
{
    private Comment() { }

    public Comment(Guid issueId, Guid? authorId, string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new DomainException("Comment body is required.");
        }

        IssueId = issueId;
        AuthorId = authorId;
        Body = body.Trim();
    }

    public Guid IssueId { get; private set; }
    public Guid? AuthorId { get; private set; }
    public string Body { get; private set; } = string.Empty;
}
