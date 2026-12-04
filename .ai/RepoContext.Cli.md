# RepoContext.Cli

Public API. Each line: source line (L), signature, then the XML summary when present. Members are indented under their type.

## RepoContext.Cli/Commands/ExportCommand.cs
- L8 `public class ExportCommand : Command<ExportCommand.Settings>`
  - L10 `public class Settings : CommandSettings`
  - L12 `public override int Execute([NotNull] CommandContext context, [NotNull] Settings settings)`

## RepoContext.Cli/Commands/QueryCommand.cs
- L9 `public class QueryCommand : Command<QueryCommand.Settings>`
  - L11 `public class Settings : CommandSettings`
    - L13 `public string Name { get; set; }`
  - L18 `public override int Execute([NotNull] CommandContext context, [NotNull] Settings settings)`

## RepoContext.Cli/Program.cs
- L6 `public class Program`
  - L8 `public static int Main(string[] args)`

