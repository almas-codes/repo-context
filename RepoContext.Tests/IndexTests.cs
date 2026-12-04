using RepoContext.Core.Indexing;

namespace RepoContext.Tests;

public class IndexTests
{
    [Fact]
    public void Scan_ExtractsPublicSymbolsWithSignaturesSummariesAndLines()
    {
        using var workspace = new TempWorkspace();

        var scan = CSharpScanner.Scan(workspace.Root);

        var customer = Single(scan, "Customer", "class");
        Assert.Equal("public class Customer", customer.Signature);
        Assert.Equal("SampleApp.Models", customer.Namespace);
        Assert.Equal("SampleApp", customer.Project);
        Assert.Equal("Models/Customer.cs", customer.FilePath);
        Assert.Equal(4, customer.Line);
        Assert.Equal("A customer account.", customer.Summary);

        var rename = Single(scan, "Rename", "method");
        Assert.Equal("public void Rename(string newName)", rename.Signature);
        Assert.Equal("SampleApp.Models.Customer.Rename", rename.QualifiedName);
        Assert.Equal(13, rename.Line);
        Assert.Equal("Renames the customer.", rename.Summary);

        var id = Single(scan, "Id", "property");
        Assert.Equal("public int Id { get; set; }", id.Signature);
        Assert.Equal("Gets or sets the customer id.", id.Summary);

        Assert.Equal("public sealed class OrderService : IOrderService",
            Single(scan, "OrderService", "class").Signature);
        Assert.Equal("public int Count { get; }",
            scan.Symbols.Single(s => s.Container == "OrderService" && s.Name == "Count").Signature);
        Assert.Equal("int Count { get; }",
            scan.Symbols.Single(s => s.Container == "IOrderService" && s.Name == "Count").Signature);
    }

    [Fact]
    public void Scan_SkipsNonPublicCodeBinObjAndGeneratedFiles()
    {
        using var workspace = new TempWorkspace();
        WriteFile(workspace.Root, "bin/Junk.cs", "public class Junk { public void Run() { } }");
        WriteFile(workspace.Root, "obj/Junk.cs", "public class Junk { public void Run() { } }");

        var scan = CSharpScanner.Scan(workspace.Root);
        var names = scan.Symbols.Select(s => s.Name).ToHashSet();

        Assert.Equal(4, scan.FileCount);
        Assert.DoesNotContain("Reset", names);      // internal member
        Assert.DoesNotContain("Helpers", names);    // internal type
        Assert.DoesNotContain("Twice", names);      // public member of an internal type
        Assert.DoesNotContain("GeneratedContract", names);
        Assert.DoesNotContain("Junk", names);
    }

    [Fact]
    public void Export_WritesIndexAndProjectFiles()
    {
        using var workspace = new TempWorkspace();

        var report = IndexExporter.Export(workspace.Root);

        var aiDir = Path.Combine(workspace.Root, ".ai");
        Assert.Equal(aiDir, report.OutputDirectory);
        Assert.Equal(new[] { "index.md", "SampleApp.md" }, report.Files);
        Assert.Equal(4, report.SourceFileCount);
        Assert.True(report.SymbolCount > 0);
        Assert.True(report.EstimatedSourceTokens > 0);

        var index = File.ReadAllText(Path.Combine(aiDir, "index.md"));
        Assert.Contains("| SampleApp |", index);

        var project = File.ReadAllText(Path.Combine(aiDir, "SampleApp.md"));
        Assert.Contains("## Models/Customer.cs", project);
        Assert.Contains("- L13 `public void Rename(string newName)`: Renames the customer.", project);
        Assert.Contains("  - L7 `public int Id { get; set; }`: Gets or sets the customer id.", project);
    }

    [Fact]
    public void Query_FindsSymbolBySimpleAndDottedName()
    {
        using var workspace = new TempWorkspace();
        var scan = CSharpScanner.Scan(workspace.Root);

        var bySimpleName = SymbolQuery.Find(scan.Symbols, "Rename");
        var byDottedName = SymbolQuery.Find(scan.Symbols, "customer.RENAME");

        Assert.Single(bySimpleName);
        Assert.Single(byDottedName);
        Assert.Equal("Models/Customer.cs", byDottedName[0].FilePath);
        Assert.Equal(13, byDottedName[0].Line);
        Assert.Empty(SymbolQuery.Find(scan.Symbols, "Reset"));
    }

    private static SymbolInfo Single(ScanResult scan, string name, string kind) =>
        scan.Symbols.Single(s => s.Name == name && s.Kind == kind);

    private static void WriteFile(string root, string relativePath, string content)
    {
        var path = Path.Combine(root, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }
}
