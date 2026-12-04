using Spectre.Console.Cli;
using RepoContext.Cli.Commands;

namespace RepoContext.Cli;

public class Program
{
    public static int Main(string[] args)
    {
        var app = new CommandApp();
        app.Configure(config =>
        {
            config.SetApplicationName("repo-context");

            config.AddCommand<ExportCommand>("export")
                .WithDescription("Index the C# source (Roslyn) and write .ai/index.md plus one file per project.");

            config.AddCommand<QueryCommand>("query")
                .WithDescription("Show the signature and location of a public symbol.");
        });

        return app.Run(args);
    }
}
