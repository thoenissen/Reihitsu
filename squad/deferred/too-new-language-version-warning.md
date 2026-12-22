# The warning for a language version newer than the newest supported one is written in four commands

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.Cli` and `Reihitsu.Tooling`, the `--lang-version` option |

## Input

- `src/Reihitsu.Cli/Program.cs`: `Main`.
- `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs`: `ExecuteAsync`.
- `src/Reihitsu.Tooling/CodeFixRunCommand.cs`: `ExecuteAsync`.
- `src/Reihitsu.Tooling/CompileFixtureCommand.cs`: `ExecuteAsync`.

Whether a value is too new has one owner, `LanguageVersionValue` in `Reihitsu.Cli`; the text of the warning does not.

## Output today

The four agree, read from the code: `Warning: C# language version '<value>' is newer than the newest supported version <version>; formatting for <version>.` The three tools put their name in front, and `compile-fixture` says "compiling" instead of "formatting".

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | lang-version-parser-owner | #2413 |
