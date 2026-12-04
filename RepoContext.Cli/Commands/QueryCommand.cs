using RepoContext.Core.Indexing;
using Spectre.Console;
using Spectre.Console.Cli;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace RepoContext.Cli.Commands;

public class QueryCommand : Command<QueryCommand.Settings>
{
    public class Settings : CommandSettings
    {
        [CommandArgument(0, "<NAME>")]
        [Description("Symbol name, e.g. Scan or CSharpScanner.Scan.")]
        public string Name { get; set; } = string.Empty;
    }

    public override int Execute([NotNull] CommandContext context, [NotNull] Settings settings)
    {
        var scan = CSharpScanner.Scan(Directory.GetCurrentDirectory());
        var matches = SymbolQuery.Find(scan.Symbols, settings.Name);

        if (matches.Count == 0)
        {
            AnsiConsole.MarkupLine($"[yellow]No public symbol matches[/] {Markup.Escape(settings.Name)}.");
            return 1;
        }

        foreach (var symbol in matches)
        {
            AnsiConsole.MarkupLine($"[cyan]{Markup.Escape(symbol.Kind)}[/] [bold]{Markup.Escape(symbol.QualifiedName)}[/]");
            AnsiConsole.MarkupLine($"  {Markup.Escape(symbol.Signature)}");
            AnsiConsole.MarkupLine($"  [blue]{Markup.Escape(symbol.FilePath)}:{symbol.Line}[/]");
            if (symbol.Summary.Length > 0)
            {
                AnsiConsole.MarkupLine($"  [grey]{Markup.Escape(symbol.Summary)}[/]");
            }
        }

        return 0;
    }
}
