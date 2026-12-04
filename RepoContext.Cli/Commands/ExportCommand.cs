using RepoContext.Core.Indexing;
using Spectre.Console;
using Spectre.Console.Cli;
using System.Diagnostics.CodeAnalysis;

namespace RepoContext.Cli.Commands;

public class ExportCommand : Command<ExportCommand.Settings>
{
    public class Settings : CommandSettings { }

    public override int Execute([NotNull] CommandContext context, [NotNull] Settings settings)
    {
        var report = AnsiConsole.Status()
            .Start("Scanning C# source with Roslyn...", _ => IndexExporter.Export(Directory.GetCurrentDirectory()));

        AnsiConsole.MarkupLine($"Indexed [yellow]{report.SymbolCount}[/] public symbols from [yellow]{report.SourceFileCount}[/] .cs files.");
        AnsiConsole.MarkupLine($"Wrote {string.Join(", ", report.Files.Select(Markup.Escape))} to [blue]{Markup.Escape(report.OutputDirectory)}[/]");
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine("[bold]Token budget[/] [grey](estimate: characters / 4)[/]");
        AnsiConsole.MarkupLine($"  Full source: ~{report.EstimatedSourceTokens:N0} tokens");
        AnsiConsole.MarkupLine($"  Index:       ~{report.EstimatedIndexTokens:N0} tokens");
        AnsiConsole.MarkupLine($"  Saving:      ~{report.SavingPercent:0}%");

        return 0;
    }
}
