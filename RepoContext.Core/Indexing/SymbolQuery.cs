namespace RepoContext.Core.Indexing;

public static class SymbolQuery
{
    /// <summary>
    /// Matches by simple name (Scan), qualified name (RepoContext.Core.X.Scan) or a dotted suffix (CSharpScanner.Scan).
    /// Case-insensitive.
    /// </summary>
    public static IReadOnlyList<SymbolInfo> Find(IEnumerable<SymbolInfo> symbols, string name) =>
        symbols.Where(s => Matches(s, name)).ToList();

    private static bool Matches(SymbolInfo symbol, string name) =>
        symbol.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
        || symbol.QualifiedName.Equals(name, StringComparison.OrdinalIgnoreCase)
        || symbol.QualifiedName.EndsWith("." + name, StringComparison.OrdinalIgnoreCase);
}
