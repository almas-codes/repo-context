# RepoContext.Core

Public API. Each line: source line (L), signature, then the XML summary when present. Members are indented under their type.

## RepoContext.Core/Indexing/CSharpScanner.cs
- L12 `public static class CSharpScanner`: Extracts public C# API symbols with Roslyn. Skips bin, obj, dot-folders and generated files.
  - L19 `public static ScanResult Scan(string root)`

## RepoContext.Core/Indexing/IndexExporter.cs
- L6 `public sealed record GeneratedFile(string Name, string Content)`: A rendered index file, relative to the output folder.
- L15 `public sealed record ExportReport(string OutputDirectory, IReadOnlyList<string> Files, int SourceFileCount, int SymbolCount, long SourceChars, long IndexChars)`: What an export wrote, plus token estimates for the saving report.
  - L24 `public long EstimatedSourceTokens { get; }`: Estimate only: characters divided by 4. Not a model tokenizer count.
  - L27 `public long EstimatedIndexTokens { get; }`: Estimate only: characters divided by 4. Not a model tokenizer count.
  - L29 `public double SavingPercent { get; }`
- L35 `public static class IndexExporter`: Writes the compact code index into <root>/.ai.
  - L37 `public const string OutputFolder`
  - L39 `public static ExportReport Export(string root)`
  - L64 `public static IReadOnlyList<GeneratedFile> Render(ScanResult scan)`: Renders index.md plus one markdown file per project. Output is deterministic.

## RepoContext.Core/Indexing/SymbolInfo.cs
- L13 `public sealed record SymbolInfo(string Project, string Namespace, string Container, string Kind, string Name, string Signature, string Summary, string FilePath, int Line)`: One public C# symbol found in the source.
  - L24 `public string QualifiedName { get; }`
- L32 `public sealed record ScanResult(IReadOnlyList<SymbolInfo> Symbols, int FileCount, long SourceChars)`: Result of scanning a repository.

## RepoContext.Core/Indexing/SymbolQuery.cs
- L3 `public static class SymbolQuery`
  - L9 `public static IReadOnlyList<SymbolInfo> Find(IEnumerable<SymbolInfo> symbols, string name)`: Matches by simple name (Scan), qualified name (RepoContext.Core.X.Scan) or a dotted suffix (CSharpScanner.Scan). Case-insensitive.

