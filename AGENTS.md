# AGENTS.md

## Purpose
`repo-context` is a .NET CLI that indexes C# source with Roslyn. `export` writes a compact Markdown index to `.ai/` (`index.md` plus one file per `.csproj`), and `query <name>` prints one public symbol's signature and location. It also reports an estimated token budget (characters / 4) for full source versus the index. Other tools in this family handle other jobs: `agent-ready` validates agent context files; this repo indexes code.

## Tech stack
- .NET SDK 10 (`net10.0`, verified with SDK 10.0.401), C# with `ImplicitUsings` and `Nullable` enabled in every project.
- Solution file uses the XML format: `RepoContext.slnx`.
- `RepoContext.Cli`: Spectre.Console.Cli 0.49.0.
- `RepoContext.Core`: Microsoft.CodeAnalysis.CSharp 5.9.0 (Roslyn).
- `RepoContext.Tests`: xUnit 2.9.3, xunit.runner.visualstudio 3.1.4, Microsoft.NET.Test.Sdk 17.14.1, coverlet.collector 6.0.4.
- No `Directory.Build.props`, `global.json`, `.editorconfig`, CI workflow, Dockerfile, or central package management.

## Repo map
| Path | Responsibility |
|---|---|
| `RepoContext.Cli/` | Executable. `Program.cs` registers `export` and `query`; `Commands/*Command.cs` holds one command per file. |
| `RepoContext.Core/Indexing/` | Library. `CSharpScanner.cs` (Roslyn extraction), `SymbolInfo.cs` (records), `IndexExporter.cs` (renders and writes `.ai/`, token estimates), `SymbolQuery.cs` (name matching). |
| `RepoContext.Tests/` | xUnit tests (`IndexTests.cs`) and `TempWorkspace.cs`, which copies the fixture. |
| `RepoContext.Tests/Fixtures/SampleApp/` | Small C# project the tests scan. Excluded from compilation; copied to test output as data. |
| `.ai/` | Output of `export` on this repo. Generated, not hand-written. |

Dependency direction: `Cli -> Core` and `Tests -> Core`. Core references nothing in the repo. Tests do not reference Cli.

## Commands (run from repo root)
- Build: `dotnet build RepoContext.slnx` (0 warnings, 0 errors).
- Test: `dotnet test RepoContext.slnx` (4 passing tests).
- Run: `dotnet run --project RepoContext.Cli -- export` and `dotnet run --project RepoContext.Cli -- query <name>`. `--help` lists both.
- Lint/format: no config in the repo. `dotnet format RepoContext.slnx` is the standard SDK tool (unverified).

## Architecture and key concepts
- **Command pipeline:** `Program.Main` builds a Spectre `CommandApp`, registers each command with `AddCommand<T>("name").WithDescription(...)`, and returns `app.Run(args)`.
- **Command shape:** `public class XCommand : Command<XCommand.Settings>` with nested `Settings : CommandSettings`. Arguments use `[CommandArgument]`; options use `[CommandOption]`. Logic runs in the synchronous `Execute`, which returns the exit code.
- **Scanning:** `CSharpScanner.Scan(root)` walks `.cs` files (skipping `bin`, `obj`, dot-folders, `node_modules`, and generated files), parses each with Roslyn, and returns `ScanResult` (symbols, file count, source characters). A symbol is public when it and every containing type are `public`, or it is an interface member. Explicit interface implementations are excluded. Project name comes from the nearest `.csproj`.
- **Export:** `IndexExporter.Export(root)` scans, renders `index.md` and `<Project>.md` (deterministic output, no timestamps), writes them to `<root>/.ai/`, and returns `ExportReport` with token estimates.
- **Query:** `SymbolQuery.Find` matches a simple name, qualified name, or dotted suffix, case-insensitively.
- The index is not stored. `query` rescans on every call.

## Conventions observed
- File-scoped namespaces that match folders (`RepoContext.Core.Indexing`, `RepoContext.Cli.Commands`).
- PascalCase types; commands are named `<Verb>Command`; one public type per file (records excepted).
- No DI container; commands use Spectre's default activator. No async code.
- Tests: xUnit `[Fact]`, global `using Xunit` from the csproj, and fixture work in a temp folder with cleanup.

## Where to change X
- **Add a CLI command:** create `RepoContext.Cli/Commands/<Verb>Command.cs` following `QueryCommand.cs`, then register it in `Program.cs`.
- **Change what is extracted:** edit `RepoContext.Core/Indexing/CSharpScanner.cs` (`ExtractSymbols` for kinds, `IsPublicApi` for visibility).
- **Change the `.ai/` layout:** edit `IndexExporter.Render`.
- **Add a test:** add a class in `RepoContext.Tests/`. Extend `Fixtures/SampleApp` for new C# shapes; keep the fixture files in git.

## Guardrails
- Do not commit `bin/`, `obj/`, or `.vs/`. They are gitignored and were never tracked.
- `.ai/` is tool output. Regenerate it with `export`; do not hand-edit it. Running `export` from the repo root overwrites `.ai/index.md` and the per-project files it names.
- The repo's own index includes `RepoContext.Tests/Fixtures/SampleApp`, so the sample project appears in `.ai/SampleApp.md`.
- No lock files and no centralized package versions; change versions only in the relevant `.csproj`.
- Keep `README.md` claims consistent with the code. Do not describe unbuilt features (MCP server, `ask`, Tree-sitter) as working.
- Before finishing, run `dotnet build RepoContext.slnx` and `dotnet test RepoContext.slnx`. Both must pass with 0 warnings.
