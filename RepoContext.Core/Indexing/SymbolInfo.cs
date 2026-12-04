namespace RepoContext.Core.Indexing;

/// <summary>One public C# symbol found in the source.</summary>
/// <param name="Project">Name of the nearest .csproj, or "NoProject".</param>
/// <param name="Namespace">Enclosing namespace, empty if none.</param>
/// <param name="Container">Enclosing type path (e.g. "Outer.Inner"), empty for top-level types.</param>
/// <param name="Kind">class, struct, interface, record, enum, delegate, method, property, field, const, event, constructor or indexer.</param>
/// <param name="Name">Simple name of the symbol.</param>
/// <param name="Signature">Declaration header without body, whitespace normalized.</param>
/// <param name="Summary">XML doc &lt;summary&gt; text, plain and capped in length; empty when absent.</param>
/// <param name="FilePath">Path relative to the scanned root, with forward slashes.</param>
/// <param name="Line">1-based line of the declaration.</param>
public sealed record SymbolInfo(
    string Project,
    string Namespace,
    string Container,
    string Kind,
    string Name,
    string Signature,
    string Summary,
    string FilePath,
    int Line)
{
    public string QualifiedName => string.Join('.',
        new[] { Namespace, Container, Name }.Where(part => part.Length > 0));
}

/// <summary>Result of scanning a repository.</summary>
/// <param name="Symbols">Public symbols, ordered by file and line.</param>
/// <param name="FileCount">Number of .cs files analyzed (bin, obj and generated files excluded).</param>
/// <param name="SourceChars">Total characters across the analyzed .cs files.</param>
public sealed record ScanResult(IReadOnlyList<SymbolInfo> Symbols, int FileCount, long SourceChars);
