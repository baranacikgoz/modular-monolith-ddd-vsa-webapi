using System.Reflection;
using Common.Domain.ResultMonad;

namespace Common.Tests.Scenarios;

/// <summary>
///     Stands in for a factory that an effect path list marks (kind <c>creates</c>): what its listed methods return is stood
///     in for exactly as a registration of the same interface would be, so the calls of an object that no registration names,
///     because the factory builds it when it is asked, are in the scenarios too. The factory itself is unchanged.
/// </summary>
#pragma warning disable CA1852 // The proxy type that DispatchProxy builds derives from this one.
internal class FactoryProxy : DispatchProxy, IStandIn
#pragma warning restore CA1852
{
    private object _target = null!;
    private ScenarioLog _log = null!;
    private OutboundCallList _list = null!;
    private HashSet<string> _methods = null!;

    /// <summary>The factory the proxy passes its calls on to.</summary>
    public object Target => _target;

    public static object Wrap(Type serviceType, object target, ScenarioLog log, OutboundCallList list, HashSet<string> methods)
    {
        var proxy = (FactoryProxy)Create(serviceType, typeof(FactoryProxy));
        proxy._target = target;
        proxy._log = log;
        proxy._list = list;
        proxy._methods = methods;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        var result = StandIns.Pass(targetMethod, _target, args);
        return _methods.Contains(targetMethod.Name)
            ? ResultShape.Rewrap(targetMethod.ReturnType, result, (type, built) => StandIns.Wrap(type, built, _log, _list))
            : result;
    }
}

/// <summary>
///     What a factory method hands back around the object it built: the object itself, a task of it, a <c>Result</c> of it.
///     Each shape knows how to take its object out, have it stood in for, and put it back, so a factory that hands back
///     another shape needs one new type here and no change to the stand-ins.
/// </summary>
internal abstract class ResultShape
{
    private static readonly ResultShape[] _shapes = [new TaskShape(), new ResultOfShape()];

    /// <summary>
    ///     <paramref name="value" /> as the factory returned it, with the interfaces the lists name inside it stood in for.
    ///     <paramref name="stand" /> turns a built object of an interface type into its stand-in, or hands it back unchanged
    ///     when the lists do not name the interface.
    /// </summary>
    public static object? Rewrap(Type type, object? value, Func<Type, object, object> stand)
    {
        if (value is null)
        {
            return null;
        }

        var shape = _shapes.FirstOrDefault(s => s.Matches(type));
        if (shape is not null)
        {
            return shape.Open(type, value, stand);
        }

        return type.IsInterface ? stand(type, value) : value;
    }

    protected abstract bool Matches(Type type);

    protected abstract object Open(Type type, object value, Func<Type, object, object> stand);

    private static bool IsOf(Type type, Type definition)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition() == definition;
    }

    private sealed class TaskShape : ResultShape
    {
        private static readonly MethodInfo _after = typeof(TaskShape).GetMethod(nameof(AfterAsync), BindingFlags.NonPublic | BindingFlags.Static)!;

        protected override bool Matches(Type type)
        {
            return IsOf(type, typeof(Task<>));
        }

        protected override object Open(Type type, object value, Func<Type, object, object> stand)
        {
            return _after.MakeGenericMethod(type.GetGenericArguments()[0]).Invoke(null, [value, stand])!;
        }

        private static async Task<T> AfterAsync<T>(Task<T> task, Func<Type, object, object> stand)
        {
            var built = await task.ConfigureAwait(false);
            return (T)Rewrap(typeof(T), built, stand)!;
        }
    }

    private sealed class ResultOfShape : ResultShape
    {
        protected override bool Matches(Type type)
        {
            return IsOf(type, typeof(Result<>));
        }

        protected override object Open(Type type, object value, Func<Type, object, object> stand)
        {
            if (((IResult)value).Error is not null)
            {
                return value;
            }

            var held = type.GetGenericArguments()[0];
            var built = type.GetProperty(nameof(Result<object>.Value))!.GetValue(value);
            var standIn = Rewrap(held, built, stand);

            // Nothing was stood in for (the held type is no listed interface): the result stays the object the factory built.
            return ReferenceEquals(standIn, built)
                ? value
                : type.GetMethod(nameof(Result<object>.Success), [held])!.Invoke(null, [standIn])!;
        }
    }
}
