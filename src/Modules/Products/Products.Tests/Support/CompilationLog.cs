using System.Collections.Concurrent;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Products.Tests.Support;

/// <summary>Every Products query EF Core compiled since the last <see cref="Clear" />. One it had compiled before is not in it.</summary>
public sealed class CompilationLog : IQueryExpressionInterceptor
{
    private readonly ConcurrentQueue<string> _compiled = new();

    public IReadOnlyList<string> Compiled => [.. _compiled];

    public void Clear() => _compiled.Clear();

    public Expression QueryCompilationStarting(Expression queryExpression, QueryExpressionEventData eventData)
    {
        _compiled.Enqueue(queryExpression.ToString());
        return queryExpression;
    }
}
