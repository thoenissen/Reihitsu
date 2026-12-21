# The file-selection rule of `reihitsu-format` has one owner

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | none — CLI-006 and CLI-007 stay as they are; only the code that implements them is shared |

## What

The rule which `*.cs` files below a directory `reihitsu-format` formats — no file below a directory named `bin` or `obj` inside the given directory, compared with the platform's path case sensitivity (CLI-006), and no file whose name ends with `.Designer.cs`, `.g.cs`, or `.g.i.cs`, compared case-insensitively (CLI-007) — gets one definition in `Reihitsu.Cli`. Three other places that restate it call that definition instead and lose their copies:

- the CLI itself, where the build-output check is a private method of the command handler and the generated-name check an internal helper of its own;
- the trivia-free measurement in `Reihitsu.Tooling`, which selects the files of a corpus as `reihitsu-format` selects them from a directory argument (`scripts/README.md`, *The trivia-free measurement*) and restates both checks because it cannot reach the CLI's;
- the architecture tests, whose build-output helper and the generated-name suffixes of the self-referential tracker scan restate both checks for the repository scans they run.

Intended behavior does not change. The change doc exists because the change touches a production project next to `Reihitsu.Tooling`.

## Why

A rule stated in four places has to be changed four times, and the copies can drift apart without a test noticing: the measurement claims to measure exactly the files `reihitsu-format` would format, and that claim holds only while its copy matches the CLI's. The copies have already drifted once: the architecture tests compare `bin` and `obj` case-insensitively on every platform, while the CLI compares them with the platform's path case sensitivity.

## Visible output changes

None — no output an end user sees changes. `reihitsu-format` selects and skips the same files, with the same summary lines, verbose lines, and exit codes, for every input (CLI-006, CLI-007). The trivia-free measurement and the architecture tests are tooling and tests, not a visible surface.

## Decisions

### The owner lives in `Reihitsu.Cli`

The rule is the CLI's behavior, specified by CLI-006 and CLI-007, so its one definition is a type of `Reihitsu.Cli` and a code owner of the CLI spec. `Reihitsu.Cli` makes its internals visible to `Reihitsu.Tooling` and `Reihitsu.ArchitectureTests`, and `Reihitsu.Tooling` references `Reihitsu.Cli`; the architecture tests already do. The owner uses the CLI's one path comparer, so the platform's case sensitivity stays decided in one place too.

### The architecture tests take the CLI's case sensitivity

The architecture tests' scans skip `bin` and `obj` as the CLI does: with the platform's path case sensitivity, not case-insensitively on every platform. On Linux, a directory named `Bin` or `Obj` below a scanned root is then scanned. The repository's builds write `bin` and `obj` in lower case and the repository holds no directory of either name in another casing, so no scan changes what it reads. Keeping a case-insensitive variant only for the tests would keep a second statement of the rule.

### The owner decides a single directory name too

One architecture test prunes its directory walk by a directory's name, before any file below it is known. The owner therefore answers both questions — whether a single directory name is a build-output name, and whether a file lies in a build-output directory below a root — from the same two names and the same comparer.

## Alternatives considered

- **A public helper in `Reihitsu.Core`** — rejected: `Reihitsu.Core` targets `netstandard2.0`, which offers neither `Path.GetRelativePath` nor `OperatingSystem.IsWindows`, so the helper would need a hand-written relative-path computation and platform probe that the CLI does not need today; `Reihitsu.Core` holds Roslyn syntax utilities and ships inside the analyzer package, where no caller selects files; and the CLI's path comparer would have to move with it.
- **Keep the copies and pin them to each other with a test** — rejected: a test that compares four copies is a fifth statement of the rule and still leaves four places to change.
- **Leave the architecture tests' case-insensitive comparison** — rejected: it keeps a second, different statement of the rule, which is the drift this change removes.
