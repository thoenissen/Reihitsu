# The file-selection rule of `reihitsu-format` has one owner

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — CLI-006 and CLI-007 stay as they are; only the code that implements them is shared |

## What

`reihitsu-format` decides which `*.cs` files below a directory it formats by one rule:

- no file below a directory named `bin` or `obj` inside the given directory, compared with the platform's path case sensitivity (CLI-006);
- no file whose name ends with `.Designer.cs`, `.g.cs`, or `.g.i.cs`, compared case-insensitively (CLI-007).

That rule gets one definition in `Reihitsu.Cli`. The two places that restate it call that definition instead and lose their copies:

- the CLI itself, where the build-output check is a private method of the command handler and the generated-name check is a separate internal helper;
- the trivia-free measurement in `Reihitsu.Tooling`. It selects the files of a corpus as `reihitsu-format` selects them from a directory argument (`scripts/README.md`, *The trivia-free measurement*), and today it restates both checks because it cannot reach the CLI's.

Intended behavior does not change. The change doc exists because the change touches a production project next to `Reihitsu.Tooling`.

## Why

A rule stated in several places has to be changed in each of them, and the copies can drift apart without a test noticing. The trivia-free measurement claims to measure exactly the files `reihitsu-format` would format. That claim holds only while its copy matches the CLI's, and `scripts/README.md` states it as a contract.

## Visible output changes

None — no output an end user sees changes. `reihitsu-format` selects and skips the same files, with the same summary lines, verbose lines, and exit codes, for every input (CLI-006, CLI-007). The trivia-free measurement is tooling, not a visible surface.

## Decisions

### The owner lives in `Reihitsu.Cli`

The rule is the CLI's behavior, specified by CLI-006 and CLI-007, so its one definition is a type of `Reihitsu.Cli` and a code owner of the CLI spec. `Reihitsu.Cli` makes its internals visible to `Reihitsu.Tooling`, and `Reihitsu.Tooling` references `Reihitsu.Cli`. The owner uses the CLI's one path comparer, so the platform's case sensitivity stays decided in one place too.

### The architecture tests keep their own helper

The architecture tests' build-output helper and the generated-name suffixes of their self-referential tracker scan stay as they are. They decide which repository files a convention scan reads, including Markdown and squad-folder scans that select no `*.cs` file. That is a different decision from which user files `reihitsu-format` formats. Binding the scans to the CLI's owner would let a later change of CLI-006 or CLI-007 silently change what the scans read. Other test projects that do not reference `Reihitsu.Cli` hold their own copies of the same scan rule, so sharing the CLI's owner would not leave the scans with one owner either.

## Alternatives considered

- **A public helper in `Reihitsu.Core`** — rejected for three reasons:
  - `Reihitsu.Core` targets `netstandard2.0`, which offers neither `Path.GetRelativePath` nor `OperatingSystem.IsWindows`. The helper would need a hand-written relative-path computation and platform probe that the CLI does not need today.
  - `Reihitsu.Core` holds Roslyn syntax utilities and ships inside the analyzer package, where no caller selects files.
  - The CLI's path comparer would have to move with it.
- **One source file linked into both `Reihitsu.Cli` and `Reihitsu.Tooling`** — rejected: Tooling would compile a second copy of the type and of the CLI's path comparer, while a project reference shares the one compiled owner.
- **Keep the copies and pin them to each other with a test** — rejected: a test that compares the copies is one more statement of the rule and still leaves each copy to change.
- **The architecture tests call the owner too** — rejected: their scans are a different decision from the CLI's selection (see *The architecture tests keep their own helper*). Sharing the owner would also add an owner member that no CLI path calls, and an `InternalsVisibleTo` for a test project.
