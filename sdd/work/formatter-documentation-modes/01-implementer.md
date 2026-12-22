Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/policy.md`, *Supported inputs* | New bullet: the one statement of the documentation modes the formatter's callers pass, with the basis of each claim (default options in this repository; run with SDK 11.0.101; read in Roslyn, not run; not checked), and that `None` stays an input of the analyzers | _N/A._ (process text) |
| `squad/failure-classes.md`, FC-040 | Marked retired, as the file's head prescribes for a class that no longer applies; points at *Supported inputs* | _N/A._ |
| `squad/failure-classes.md`, *Documentation-comment ownership* | FC-040 removed from the matrix's classes; the axis "Documentation mode" removed, because one member was left | _N/A._ |
| `squad/roles/test-implementer.md`, unsupported shapes | "each documentation mode where ... can occur" became a `///` and a `/** */` comment where one can occur, parsed as documentation comments; points at *Supported inputs* | _N/A._ |

FC-040 is retired rather than reworded: it says that the CLI and a code fix answer differently, and it stands under *Unsupported shapes*, whose check only the formatter and code fixes ask (`rg -l FindUnsupportedSyntax src` finds no file in `Reihitsu.Analyzer`).

What the repository's code shows, checked here:

- CLI: `FormatCommandHandler.cs:152` and `PipelineTraceCommand.cs:174` start from `CSharpParseOptions.Default` and change only the language version.
- Playground: `PlaygroundFormatter.cs:76` parses without options.
- Tooling: `FixtureRunner.cs:208` and `:638` use `new CSharpParseOptions(languageVersion)`; `TriviaFreeCommand.cs:175` uses the default options.
- No file of `Reihitsu.Formatter` or `Reihitsu.Analyzer.CodeFixes` sets or reads a documentation mode.
- Analyzers and `None`: RH0002 and its rule page exist for this case.

The claims about `dotnet format`, `MSBuildWorkspace`, and the IDE project system come from the issue. I did not repeat them; the text states each with the issue's evidence.

## Policy owners
`rg -ni "documentation.?mode" sdd/*.md squad .claude AGENTS.md CLAUDE.md CONTRIBUTING.md scripts/README.md`, without `squad/notes/` and `squad/deferred/`: the owner is `sdd/policy.md`, *Supported inputs*; `squad/failure-classes.md` and `squad/roles/test-implementer.md` point there. `scripts/README.md:139` describes the fixture runner for analyzers, is correct, and is unchanged.

## Production diff size
No file under `src`.

## Deleted special cases
_N/A._

## Tests run
`scripts/test.sh --project architecture`: Passed! - Failed: 0, Passed: 331, Skipped: 0, Total: 331.

## Disputed tests or scope
For the spec author. I edited none of these; line numbers are of this commit.

The clauses that name `None`:

- `line-breaks-lists-expressions.md`: FMT-BREAK-012 (205) and FMT-BREAK-038 (2134) decide it with an example. FMT-BREAK-075 (4033) says "In the mode `None` it is an ordinary comment".
- `structural-transforms.md`: FMT-STRUCT-019 (1089); FMT-STRUCT-030 (2104, 2108, and the example at 2148). FMT-STRUCT-030 rests on SHARED-DOC-004, which analyzers share.
- `pipeline.md`: FMT-PIPE-031 (3396). Lines 3335 and 3377 qualify by `Parse` or `Diagnose`.

Not named by the issue:

- `unsupported-syntax.md`: "in every documentation mode" in the refusal clauses of FMT-UNSUP-004, -008, -009, -011 to -018, -020, -021, -022, -024, and -025 (lines 121, 301, 381, 607, 735, 827, 924, 1042, 1144, 1238, 2062, 2114, 2311, 2383, 2620, 2742). It covers `None` implicitly. FMT-UNSUP-009 (398) also qualifies by `Parse` and `Diagnose`.
- `line-breaks-statements.md`: FMT-BREAK-073 (1088) decides the case of documentation comments that are "not parsed", without the word `None`.
- `line-breaks-declarations.md`: FMT-BREAK-065 (993, 1084) qualifies by `Parse` or `Diagnose`; check whether the qualifier still says anything.

Specs under `sdd/specs/shared/` also name modes (for example `code-fixes.md:221`, `ordering-move-safety.md:1055`, `empty-type-declarations.md`). The issue keeps what analyzers and shared code say about `None`.

Many formatter tests parse with an explicit mode; the issue keeps those with `None` as characterization tests. If a spec example is dropped, a test that cites its requirement stays.

## Architecture findings
_None._

## Follow-up candidates
_None._
