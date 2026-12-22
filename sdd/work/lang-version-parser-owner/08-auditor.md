Role: auditor
Commit: dd0957212bf400a86be34294b3e31a8d0f01141c
Verdict: pass

## Scope
Full audit of `dd09572` against `origin/main` at `c4d9a26be7aaf1a0b9da3724a698d506207a207a`, which is the merge base. The diff is what the handovers describe; since the cleaner's build at `4df6390` only files under `sdd/work/` changed. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`. No build or test was run: no finding turned on one.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

How the behavior was traced, old code against new, for each input class of `02-skeptic.md`:

- **Invalid value** (`99`, empty, blank, `{0}`, option-like): the sentence has the same literals; the value is an interpolation hole, never a format string. Both first letters are literals, so no culture reaches them.
- **Missing value**: `Program.ParseArguments` reports it after its loop; `ToolLanguageVersionOption` reports it before it reads the argument. Neither passes `null` to Roslyn's parser.
- **Repeated option**: in the tools the repetition is still reported before a missing or an invalid value. In `Program` the last value wins and resets the too-new mark, and the first argument error is kept.
- **Valid and too-new values**: `Resolve` and `ExceedsMaximum` are called on the same version as before; the exceeding value is kept as written.
- **Changed `ref` to `out`**: `trace` and `compile-fixture` now get the default version on a failed parse, where the old code left the earlier value. Both callers return at once on failure and read nothing, so no output depends on it.
- **New `using Reihitsu.Cli` in `Reihitsu.Tooling`**: both assemblies have a type `ExitCodes`. The one in `Reihitsu.Tooling` still binds, because the enclosing namespace comes before a `using` of the file.

Issue requirements: the sentence and the parsing have one owner, all commands reach it, and every command keeps its text, as the issue's comment asks. One common text, exactly one method, and `Reihitsu.Core` as the location are dropped with reasons in the change doc and in `00-lead.md` (decisions 1, 3, 5).

Visible output: every changed expected value of `reihitsu-format` is the message CLI-002 states verbatim, or the value as written that CLI-004 states.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Is the argument `--lang-version`? | One argument, compared with `LanguageVersionValue.OptionName`, only in front of `--` | The same comparison in `Program`, `PipelineTraceCommand`, `CodeFixRunCommand`, `CompileFixtureCommand` | Same constant, ordinal, case-sensitive | ok |
| Was the option repeated? | `specified`, set only by a successful parse | The old flags of `trace` and `Reihitsu.Tooling` | Same; a failed parse ends the command, so the flag's value after it is never read | ok |
| Is the value missing? | `argumentIndex >= args.Length` | `Program`: an option still waiting for its value after the loop | Both keep a missing value from the parser; an empty value counts as given in both | ok |
| Is the value a language version, and is it too new? | The value as given | None left | One owner | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Valid values, their resolution, the too-new mark, the sentence for an invalid value | `LanguageVersionFacts.TryParse`, `ExceedsMaximum(`, and `Expected a C# language version` have one hit each outside the resolver: `LanguageVersionValue.TryParse` | one owner |
| Newest version and lowering | `LanguageVersionResolver` | unchanged, called |
| Repeated option and missing value of the tools | `ToolLanguageVersionOption.TryParse` | one owner |
| Missing value of `reihitsu-format` | `Program.ParseArguments`, for all its options with a value | justified difference: its own message and its last-value-wins rule |
| Sentence of the too-new warning | `Program.Main`, `PipelineTraceCommand.ExecuteAsync`, `CodeFixRunCommand.ExecuteAsync`, `CompileFixtureCommand.ExecuteAsync` | not changed by the run and kept by the change doc; see Follow-up candidates |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ProgramTests.ParseArgumentsLangVersionInvalidValueReturnsArgumentError` | CLI-002 message, value quoted as written, option-like value consumed | Any other text; `--check` taken as a flag | equality, `CheckOnly` | ok |
| `ProgramTests.ParseArgumentsLangVersionInvalidValueIsReportedAlikeUnderTurkishCulture` and its `trace` counterpart | No culture in the sentence | `İnvalid` or `ınvalid` | equality, with a check that the runtime has the Turkish rules | ok |
| `ProgramTests.ParseArgumentsValidLangVersionAfterInvalidOneKeepsArgumentError` | First error wins | Error cleared or replaced | equality | ok |
| `ProgramTests.ParseArgumentsLangVersionUpperCasePreviewIsClampedAndKeptAsWritten` | CLI-004 lowering, value as written | Normalized value | equality | ok |
| `CliEndToEndTests.MainLangVersionInvalidValueReturnsErrorAndLeavesFileUntouched` | CLI-002 end to end | Other stream, order, or exit code; file changed | equality of both streams; usage text taken from `--help` and checked to be the usage | ok |
| Argument-error rows of `trace` and `apply-fix` | Message and order of the checks | Repetition reported after a missing or an invalid value | whole standard error | ok |
| Three argument-error tests of `compile-fixture` | Message behind the tool's name, then the usage | Doubled name, other text | whole standard error | ok; the check order is pinned through `trace` and `apply-fix`, which call the same method |
| `PREVIEW` rows of the three tools | Warning quotes the value as written | Normalized value, second warning | whole standard error | ok |

## Failure classes dismissed
- FC-001, FC-002, FC-003: checked, see Guard scope; both sides of each boundary are tested.
- FC-015, FC-016: checked, see Policy ownership; no copy of the parser or its sentence survives.
- FC-017, FC-033, FC-034, FC-035: checked, see Assertion adequacy; the expected values passed on the unchanged code and match the spec text.
- FC-031: checked; the class summary of `CodeFixRunCommand` and the comment in `Program.ParseArguments` describe the new code, and nothing else refers to the removed methods.
- FC-032: the build and the focused tests ran on the final compiled state.
- FC-037: the run claims no text-only change.
- FC-044: no result of the compiler is modeled; Roslyn's parser is asked.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046, and every matrix: no token, trivia, node, formatter phase, analyzer, code fix, or precheck is touched.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
- Cleanup, no defect: the sentence `Warning: C# language version '<value>' is newer than the newest supported version <version>; formatting for <version>.` is written in `Program.Main`, `PipelineTraceCommand.ExecuteAsync`, and `CodeFixRunCommand.ExecuteAsync`, and with `compiling` in `CompileFixtureCommand.ExecuteAsync`. The copies agree today, apart from the tool's name and that verb, by reading them. Structural cause: one rule stated in more than one place. The change doc keeps the warning with each command on purpose, so this is no finding; the register holds no entry for it. It damages no user code; no corpus file applies, since no syntax is involved.
