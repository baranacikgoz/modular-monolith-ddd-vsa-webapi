using System.Linq.Expressions;

namespace Common.Application.BackgroundJobs;

public interface IRecurringBackgroundJobs
{
    void AddOrUpdate(string recurringJobId, Expression<Action> methodCall, Func<string> cronExpression);
    void AddOrUpdate<T>(string recurringJobId, Expression<Action<T>> methodCall, Func<string> cronExpression);
    void AddOrUpdate(string recurringJobId, Expression<Func<Task>> methodCall, Func<string> cronExpression);
    void AddOrUpdate<T>(string recurringJobId, Expression<Func<T, Task>> methodCall, Func<string> cronExpression);

    /// <summary>
    /// Deletes the stored schedule of a retired job. Does nothing when no job has this id.
    /// </summary>
    void RemoveIfExists(string recurringJobId);
}
