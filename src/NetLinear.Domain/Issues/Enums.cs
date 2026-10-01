namespace NetLinear.Domain.Issues;

public enum WorkflowCategory
{
    Backlog = 0,
    Todo = 1,
    InProgress = 2,
    Done = 3,
    Canceled = 4
}

public enum IssuePriority
{
    None = 0,
    Low = 1,
    Medium = 2,
    High = 3,
    Urgent = 4
}

public enum IssueRelationType
{
    Blocks = 0,
    Duplicate = 1,
    RelatesTo = 2
}

public enum NotificationKind
{
    Assignment = 0,
    Mention = 1,
    StateChange = 2,
    Comment = 3
}

public enum ActivityEventKind
{
    Created = 0,
    FieldChanged = 1,
    StateChanged = 2,
    Commented = 3,
    Related = 4
}
