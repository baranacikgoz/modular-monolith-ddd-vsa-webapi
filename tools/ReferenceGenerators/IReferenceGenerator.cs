namespace ReferenceGenerators;

/// <summary>
///     One reference the code can say about itself. A generator reads what it needs from the repository, returns the
///     document it wrote and the problems it found while reading; it never writes a file, <see cref="Program" /> does.
/// </summary>
internal interface IReferenceGenerator
{
    /// <summary>The name on the command line and the stem of the file the document is written to.</summary>
    string Name { get; }

    GeneratedReference Generate();
}

/// <param name="Document">What is written, as JSON.</param>
/// <param name="Problems">What the code gets wrong in the eyes of the generator. Any problem fails the run.</param>
/// <param name="Summary">One line for the terminal.</param>
internal sealed record GeneratedReference(object Document, IReadOnlyList<string> Problems, string Summary);
