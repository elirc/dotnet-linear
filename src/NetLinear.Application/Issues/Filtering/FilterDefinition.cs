namespace NetLinear.Application.Issues.Filtering;

public sealed record FilterDefinition(IReadOnlyList<FilterTerm> Terms)
{
    public static readonly FilterDefinition Empty = new([]);
}

public sealed record FilterTerm(string Field, FilterOperator Operator, IReadOnlyList<string> Values);

public enum FilterOperator
{
    Eq,
    Neq,
    In,
    Gte,
    Lte,
    Contains
}
