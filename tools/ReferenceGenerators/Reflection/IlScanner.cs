using System.Reflection;
using System.Reflection.Emit;

namespace ReferenceGenerators.Reflection;

/// <summary>What a method of the host does at the level reflection can see: what it constructs, calls, takes the token of and names.</summary>
/// <param name="Constructed">The constructors of the objects it creates, in order.</param>
/// <param name="Calls">The methods it calls, in order.</param>
/// <param name="Tokens">The methods and constructors it takes a token of (what an expression tree such as <c>job =&gt; job.Run()</c> is made of), each with the number of calls that came before it.</param>
/// <param name="Strings">Its string literals in order, each with the number of calls that came before it.</param>
internal sealed record IlFacts(
    IReadOnlyList<MethodBase> Constructed,
    IReadOnlyList<MethodBase> Calls,
    IReadOnlyList<(MethodBase Method, int CallsBefore)> Tokens,
    IReadOnlyList<(string Text, int CallsBefore)> Strings)
{
    public static readonly IlFacts Empty = new([], [], [], []);

    /// <summary>
    ///     The tokens taken after the call at <paramref name="firstCall" /> was made and before the call at
    ///     <paramref name="lastCall" />: the arguments of that call when the first is the one before it.
    /// </summary>
    public IEnumerable<MethodBase> TokensBetween(int firstCall, int lastCall) =>
        Tokens.Where(token => token.CallsBefore >= firstCall && token.CallsBefore <= lastCall).Select(token => token.Method);

    /// <summary>The string literals loaded in the same window as <see cref="TokensBetween" />.</summary>
    public IEnumerable<string> StringsBetween(int firstCall, int lastCall) =>
        Strings.Where(text => text.CallsBefore >= firstCall && text.CallsBefore <= lastCall).Select(text => text.Text);
}

/// <summary>
///     Reads the instructions of a method body. Reflection stops at the signature of a method; the question "which module
///     creates this event" is answered by the <c>newobj</c> that names its constructor, and "which job does this registration
///     run" by the <c>ldtoken</c> an expression tree takes of the job method. The instructions are decoded by their operand
///     size and only the operands that name a method, a constructor or a string are resolved.
/// </summary>
internal static class IlScanner
{
    private static readonly Dictionary<short, OpCode> _opCodes = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(field => (OpCode)field.GetValue(null)!)
        .ToDictionary(code => code.Value);

    // Private members are the point: the code of a lambda or an async method is a private member the compiler wrote.
#pragma warning disable S3011
    private const BindingFlags AllDeclared =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
#pragma warning restore S3011

    /// <summary>Every method and constructor a type declares, the ones the compiler wrote included.</summary>
    public static IEnumerable<MethodBase> MethodsOf(Type type)
    {
        return type.GetConstructors(AllDeclared).Cast<MethodBase>()
            .Concat(type.GetMethods(AllDeclared))
            .Concat(type.TypeInitializer is null ? [] : [type.TypeInitializer]);
    }

    public static IlFacts Scan(MethodBase method)
    {
        byte[]? il;
        try
        {
            il = method.GetMethodBody()?.GetILAsByteArray();
        }
        catch (Exception ex) when (ex is BadImageFormatException or InvalidOperationException or NotSupportedException)
        {
            return IlFacts.Empty;
        }

        if (il is null)
        {
            return IlFacts.Empty;
        }

        var constructed = new List<MethodBase>();
        var calls = new List<MethodBase>();
        var tokens = new List<(MethodBase, int)>();
        var strings = new List<(string, int)>();
        var typeArguments = method.DeclaringType is { IsGenericType: true } declaring ? declaring.GetGenericArguments() : null;
        var methodArguments = method is { IsGenericMethod: true } ? method.GetGenericArguments() : null;

        var position = 0;
        while (position < il.Length)
        {
            var code = Next(il, ref position);
            var operandStart = position;
            position += OperandSize(il, operandStart, code.OperandType);
            if (code.OperandType is not (OperandType.InlineMethod or OperandType.InlineTok or OperandType.InlineString))
            {
                continue;
            }

            var token = BitConverter.ToInt32(il, operandStart);
            if (code == OpCodes.Ldstr)
            {
                if (TryResolve(() => method.Module.ResolveString(token)) is { } text)
                {
                    strings.Add((text, calls.Count));
                }

                continue;
            }

            var target = code == OpCodes.Ldtoken
                ? TryResolve(() => method.Module.ResolveMember(token, typeArguments, methodArguments) as MethodBase)
                : TryResolve(() => method.Module.ResolveMethod(token, typeArguments, methodArguments));
            if (target is null)
            {
                continue;
            }

            if (code == OpCodes.Newobj)
            {
                constructed.Add(target);
            }
            else if (code == OpCodes.Call || code == OpCodes.Callvirt)
            {
                calls.Add(target);
            }
            else if (code == OpCodes.Ldtoken)
            {
                tokens.Add((target, calls.Count));
            }
        }

        return new IlFacts(constructed, calls, tokens, strings);
    }

    private static OpCode Next(byte[] il, ref int position)
    {
        var first = il[position++];
        if (first != 0xFE)
        {
            return _opCodes[first];
        }

        return _opCodes[unchecked((short)(0xFE00 | il[position++]))];
    }

    private static int OperandSize(byte[] il, int at, OperandType type)
    {
        return type switch
        {
            OperandType.InlineNone => 0,
            OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
            OperandType.InlineVar => 2,
            OperandType.InlineI8 or OperandType.InlineR => 8,
            OperandType.InlineSwitch => 4 + (4 * BitConverter.ToInt32(il, at)),
            _ => 4
        };
    }

    // A token that cannot be resolved (a type of an assembly that is not on disk) is a call the scan cannot name, not a failed scan.
    private static T? TryResolve<T>(Func<T?> resolve)
        where T : class
    {
        try
        {
            return resolve();
        }
        catch (Exception ex) when (ex is ArgumentException or BadImageFormatException or FileNotFoundException or FileLoadException
                                       or TypeLoadException or NotSupportedException or InvalidOperationException or MissingMemberException)
        {
            return null;
        }
    }
}
