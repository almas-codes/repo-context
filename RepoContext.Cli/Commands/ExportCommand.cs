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
        AnsiConsole.MarkupLine("[bold]Token estimate[/] [grey](characters / 4; an estimate, not a model tokenizer count)[/]");
        AnsiConsole.MarkupLine($"  All .cs source analyzed (excludes bin, obj, generated): ~{report.EstimatedSourceTokens:N0} tokens");
        AnsiConsole.MarkupLine($"  Index written to .ai/:                                  ~{report.EstimatedIndexTokens:N0} tokens");
        AnsiConsole.MarkupLine(report.SavingPercent >= 0
            ? $"  Estimated reduction: ~{report.SavingPercent:0}%"
            : $"  The index is ~{-report.SavingPercent:0}% larger than the source; it saves nothing here.");

        return 0;
    }
}
