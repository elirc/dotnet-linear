using System.Linq.Expressions;
using NetLinear.Domain.Issues;

namespace NetLinear.Application.Issues.Filtering;

public static class IssueFilterEngine
{
    public static IQueryable<Issue> Apply(IQueryable<Issue> query, FilterDefinition? filter)
    {
        if (filter?.Terms is null || filter.Terms.Count == 0)
        {
            return query;
        }

        foreach (var term in filter.Terms)
        {
            query = ApplyTerm(query, term);
        }

        return query;
    }

    private static IQueryable<Issue> ApplyTerm(IQueryable<Issue> query, FilterTerm term)
    {
        var field = term.Field.Trim().ToLowerInvariant();
        var values = term.Values.Where(value => !string.IsNullOrWhiteSpace(value)).ToArray();
        if (values.Length == 0)
        {
            return query;
        }

        return field switch
        {
            "assignee" or "assigneeid" => ApplyGuid(query, issue => issue.AssigneeId, term.Operator, values),
            "state" or "stateid" => ApplyGuid(query, issue => issue.StateId, term.Operator, values),
            "project" or "projectid" => ApplyGuid(query, issue => issue.ProjectId, term.Operator, values),
            "cycle" or "cycleid" => ApplyGuid(query, issue => issue.CycleId, term.Operator, values),
            "priority" => ApplyPriority(query, term.Operator, values),
            "duedate" => ApplyDate(query, issue => issue.DueDate, term.Operator, values),
            "createdat" => ApplyDateTime(query, issue => issue.CreatedAt, term.Operator, values),
            "text" or "q" => ApplyText(query, values[0]),
            _ => query
        };
    }

    private static IQueryable<Issue> ApplyGuid(
        IQueryable<Issue> query,
        Expression<Func<Issue, Guid?>> selector,
        FilterOperator op,
        IReadOnlyList<string> rawValues)
    {
        var values = rawValues.Select(value => Guid.TryParse(value, out var guid) ? guid : (Guid?)null)
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .ToArray();

        if (values.Length == 0)
        {
            return query;
        }

        return op switch
        {
            FilterOperator.Neq => query.Where(NotIn(selector, values)),
            _ => query.Where(In(selector, values))
        };
    }

    private static IQueryable<Issue> ApplyPriority(IQueryable<Issue> query, FilterOperator op, IReadOnlyList<string> rawValues)
    {
        var values = rawValues
            .Select(value => Enum.TryParse<IssuePriority>(value, true, out var priority) ? priority : (IssuePriority?)null)
            .Where(value => value.HasValue)
            .Select(value => value!.Value)
            .ToArray();

        return values.Length == 0
            ? query
            : op == FilterOperator.Neq
                ? query.Where(issue => !values.Contains(issue.Priority))
                : query.Where(issue => values.Contains(issue.Priority));
    }

    private static IQueryable<Issue> ApplyDate(
        IQueryable<Issue> query,
        Expression<Func<Issue, DateOnly?>> selector,
        FilterOperator op,
        IReadOnlyList<string> rawValues)
    {
        if (!DateOnly.TryParse(rawValues[0], out var value))
        {
            return query;
        }

        return op switch
        {
            FilterOperator.Gte => query.Where(Compare(selector, value, ExpressionType.GreaterThanOrEqual)),
            FilterOperator.Lte => query.Where(Compare(selector, value, ExpressionType.LessThanOrEqual)),
            FilterOperator.Neq => query.Where(Compare(selector, value, ExpressionType.NotEqual)),
            _ => query.Where(Compare(selector, value, ExpressionType.Equal))
        };
    }

    private static IQueryable<Issue> ApplyDateTime(
        IQueryable<Issue> query,
        Expression<Func<Issue, DateTimeOffset>> selector,
        FilterOperator op,
        IReadOnlyList<string> rawValues)
    {
        if (!DateTimeOffset.TryParse(rawValues[0], out var value))
        {
            return query;
        }

        return op switch
        {
            FilterOperator.Gte => query.Where(issue => issue.CreatedAt >= value),
            FilterOperator.Lte => query.Where(issue => issue.CreatedAt <= value),
            _ => query
        };
    }

    private static IQueryable<Issue> ApplyText(IQueryable<Issue> query, string value)
    {
        var text = value.Trim().ToLowerInvariant();
        return query.Where(issue =>
            issue.Key.ToLower().Contains(text) ||
            issue.Title.ToLower().Contains(text) ||
            (issue.Description != null && issue.Description.ToLower().Contains(text)));
    }

    private static Expression<Func<Issue, bool>> In(Expression<Func<Issue, Guid?>> selector, Guid[] values)
    {
        var body = Expression.AndAlso(
            Expression.NotEqual(selector.Body, Expression.Constant(null, typeof(Guid?))),
            Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [typeof(Guid)], Expression.Constant(values), Expression.Property(selector.Body, "Value")));

        return Expression.Lambda<Func<Issue, bool>>(body, selector.Parameters);
    }

    private static Expression<Func<Issue, bool>> NotIn(Expression<Func<Issue, Guid?>> selector, Guid[] values)
    {
        var inExpression = In(selector, values);
        return Expression.Lambda<Func<Issue, bool>>(Expression.Not(inExpression.Body), selector.Parameters);
    }

    private static Expression<Func<Issue, bool>> Compare<T>(
        Expression<Func<Issue, T?>> selector,
        T value,
        ExpressionType expressionType)
        where T : struct
    {
        var constant = Expression.Constant(value, typeof(T?));
        var body = Expression.MakeBinary(expressionType, selector.Body, constant);
        return Expression.Lambda<Func<Issue, bool>>(body, selector.Parameters);
    }
}
