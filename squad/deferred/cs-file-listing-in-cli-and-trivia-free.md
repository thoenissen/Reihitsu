# The recursive `*.cs` listing of a directory argument is written in both the CLI and the trivia-free measurement

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.Cli` file selection, `Reihitsu.Tooling` trivia-free measurement |

## Input

- `src/Reihitsu.Cli/FormatCommandHandler.cs`: `CollectFiles`, through `IFileSystem.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories)`.
- `src/Reihitsu.Tooling/TriviaFreeCommand.cs`: `SelectFiles`, through `Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)`.

The exclusions both apply after listing (build-output segments, generated-file names) have one owner, `FileSelection` in `Reihitsu.Cli`; the listing itself does not. `scripts/README.md` states that the measurement's corpus is the set of files `reihitsu-format` formats from a directory argument.

## Output today

The two agree: both make the same call with the same pattern and search option, read from the code. A later change to how the CLI lists files would need the measurement's line changed too.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | file-selection-rule-owner | #2392 |
