Role: auditor
Commit: 191c62b4250c6405c2ad9157ac9a743b9f896262
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used.

## Scope
Head `191c62b4` on `claude/trusting-brahmagupta-mhqnbw` (checked out, clean tree); base `origin/main` `09320fb7`, equal to `git ls-remote origin refs/heads/main` and an ancestor of the head. Full audit of the run's diff (thoenissen/Reihitsu#2175, tooling lane): `scripts/trivia-free.sh`, `scripts/trivia-free/`, `scripts/README.md`, `sdd/policy.md`, `.claude/commands/coordinator.md`, eight new files under `src/Reihitsu.Tooling/`, two test classes under `tests/Reihitsu.Tooling.Test/Unit/`. The diff matches the handovers. `scripts/lane-check.sh tooling` on the head: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

Counterparts opened outside the diff: `src/Reihitsu.Cli/FormatCommandHandler.cs` (`IsInBuildOutputDirectory`, `GetSkipResult`, `ProcessFileAsync`), `GeneratedFileUtilities.cs`, `PathComparison.cs`, `src/Reihitsu.Tooling/ExitCodes.cs`, `scripts/compile-fixture.sh`, the harness `sdd/work/coordinator/inventory/trivia-free-harness/Program.cs` on `origin/coordinator`, and the v1.7.0 tag's `Reihitsu.Tooling`, `LanguageVersionResolver`, `ReihitsuFormatter.GetDocumentSkipReason`, and `UnsupportedSyntax` (the coordinator's fallback copies the measurement onto the previous tag; every API it uses exists there).

Executed: `scripts/trivia-free.sh` over three fixture directories under `/tmp/audit-tf/` — a comment between two tokens (`int/* c */x;`, `int x; /* c */ int y;`), `/* c */` in front of a member, `/** c */` on its own line, CRLF with own-line and end-of-line comments, a multi-line `/* */` spanning a line break between tokens, a region inside a method body, a header comment followed by a blank line, leading blank lines and leading indentation, a trailing comment and trailing blank lines at the end of the file, no final line break, CR-only line endings, a trailing tab line. All 17 measured files passed; the invalid `#region` after code was counted under `skipped for syntax errors`. Exit code 0.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Tooling.Test/Unit/TriviaFreeCommandMeasurementTests.cs`, `TriviaFreeCommandArgumentTests.cs` | FC-017, FC-003 | – | PR-introduced | Three behaviors that `scripts/README.md` documents and the code implements have no assertion, so a regression in them stays green. (a) "one [comment] between code on a line leaves one space" — `TriviaFreeCommentRemover.RemoveAt`, the branch that adds `SyntaxFactory.Space`: every comment variant of `ExecuteAsyncRemovesCommentsBeforeFormatting` stands on its own line or at the end of a line, so dropping that space would turn `int/* c */x;` into `intx;`, report the file under `not measured, comment removal failed`, and no test fails. (b) The skip mapping `TriviaFreeMeasurement.GetSkipStatus`: only `Generated` is tested; swapping `SyntaxErrors` and `HiddenCode`, or counting either as measured, is not caught (`skipped for syntax errors` and `skipped for hidden code` are never asserted). (c) A clone: `ExecuteAsyncClonesAndMeasuresACloneUrl` asserts only the total, not that the corpus header names the commit it measured (`== <url> (<short sha>) ==`), which the README promises. Members that hold under an assertion: own-line `//`, `/* */`, `///`; end-of-line `//`; regions-only; `#pragma`, `#nullable`, `#if`, region + `#nullable`; `bin`/`obj`/generated names; generated header; LF/CRLF; culture. I ran (a) by hand: the behavior holds today. | Add a `DataRow` with a comment between two tokens on one line (`class C\n{\n    int/* c */x;\n}\n`, expected `measured: 1`, `passed: 1 / 1`); add a file with a syntax error and assert `skipped for syntax errors: 1`, and one with code hidden by `#if` as the formatter defines it and assert `skipped for hidden code: 1`; in the clone test, read the fixture repository's `git rev-parse --short=12 HEAD` and assert the header holds it. |
| 2 | low | `src/Reihitsu.Tooling/TriviaFreeFileResult.cs` `IsMeasured`; `Enumerations/TriviaFreeFileStatus.cs` `FormatterError`; `src/Reihitsu.Tooling/ExitCodes.cs` `Success`; `scripts/README.md` *The trivia-free measurement* | FC-031 | – | PR-introduced | Text that does not describe the new code: `IsMeasured` says a measured file "was formatted from both inputs", but `MinifierFailed` counts as measured and its trivia-free form was never formatted; `FormatterError` says "the formatter threw", but `TriviaFreeMeasurement.Format` also gives it when the formatter skips one of the two inputs (`skipped by the formatter (...)`); `ExitCodes.Success` enumerates what success means per command (fixtures, lanes) and now also serves a measurement that ran whatever its pass rate, which it does not name; the README's list of per-corpus counts omits `not measured, comment removal failed` and `not measured, measurement error`, which the report writes, and states the total line as `(<rate> %)`, while `FormatRate` writes `(no file measured)` when nothing was measured; the README's synopsis does not name `--help`/`-h`. Comment and documentation only; cannot reach compiled behavior. | Reword the two summaries and the `ExitCodes.Success` summary to cover the measurement; add the two counts and the `no file measured` form to the README paragraph, and `--help` to its synopsis. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Regions are removed with the comments (`hasOnlyRegions`, `TriviaFreeMeasurement.Measure`) | every directive trivia of the original root, into structured trivia | the exclusion `withoutCommentsRoot.ContainsDirectives` after removal | regions only → all removed → no directive left → measured; any other directive → nothing removed → excluded. Both sides tested (regions-only test; four other-directive rows, one with regions) | holds |
| A file is left out as the CLI leaves it out (`TriviaFreeCommand.SelectFiles`, `IsInBuildOutputDirectory`) | segments of the path relative to the corpus root minus the file name; the full path's ending | `FormatCommandHandler.IsInBuildOutputDirectory` with `PathComparison.Comparer`; `GeneratedFileUtilities.IsGeneratedFile` | same segment span (root excluded, file name excluded), same comparer per platform, same three suffixes with `OrdinalIgnoreCase` on the full path | holds |
| A file is skipped before measuring (`GetSkipStatus`) | the whole parsed file | `ReihitsuFormatter.GetDocumentSkipReason`, which the CLI's `GetSkipResult` also calls; both parse with `CSharpParseOptions.Default` at `MaxSupportedLanguageVersion` | one owner, both callers; an unknown reason throws in both | holds |
| A removed comment owns its line / ends its line / sits between code (`TriviaFreeCommentRemover.RemoveAt`) | the trivia list of one token side, the whitespace around the comment, and the line-start state carried across tokens | `HaveSameTokens` + `HasErrors` after removal (any separator lost shows as `CommentRemovalFailed`) | identical to the harness's `CommentRemover.Process` (traced branch by branch: the skip condition `followed \|\| (end && lineStart)` is the negation of the port's space condition). Constructed cells all pass | holds |
| Space between two tokens in M (`TriviaFreeMinifier.NeedsSpace`) | the two token texts; only simple tokens are lexed as a pair | the reparse loop in `Minify`, which is the authority (same tokens, no error) | the pairwise check is only a first guess; identical to the harness | holds |
| A file passes (`Compare`) | normalized full text (CRLF→LF, trailing `\n`/space trimmed) and gaps between tokens 1..n-1 | the report's gap classes | a file can only be `Differs` with zero gaps when the texts differ outside every interior gap; not constructed (see *Hints*) | holds |
| A corpus is a clone URL (`IsCloneUrl`) | the argument contains `://` | the directory-exists check in the first loop | complementary; documented | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which files `reihitsu-format` formats from a directory (`rg -n '"\.g\.cs"\|Designer\.cs\|"bin"\|"obj"' src tests --glob '*.cs'`) | `Reihitsu.Cli.GeneratedFileUtilities.IsGeneratedFile`, `FormatCommandHandler.IsInBuildOutputDirectory` + `PathComparison.Comparer`; `Reihitsu.Tooling.TriviaFreeCommand._generatedFileSuffixes`/`IsInBuildOutputDirectory` (new); `tests/Reihitsu.ArchitectureTests/Helpers/BuildOutputDirectories.cs`, `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` (existing) | More than one owner, justified by the diff (the CLI's checks are internal/private, sharing them is a production change outside the tooling lane) and decided by the lead (`00-lead.md`, decision 4, follow-up recorded). Parity traced: holds (see *Guard scope*). Not a new finding |
| Document skip reasons (`rg -n "GetDocumentSkipReason" src`) | `ReihitsuFormatter.GetDocumentSkipReason`; callers `FormatCommandHandler`, `PipelineTraceCommand`, `TriviaFreeMeasurement` | one owner |
| Parse language version (`rg -n "MaxSupportedLanguageVersion" src`) | `LanguageVersionResolver.MaxSupportedLanguageVersion` (`CSharp15`, the harness's value) | one owner |
| Pass criterion and region rule of the measurement | stated in `sdd/policy.md` *Formatter completeness*, `scripts/README.md`, the script header, and `TriviaFreeMeasurement`'s summary; implemented once in `TriviaFreeMeasurement` | the code is the one owner; the four texts agree |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ExecuteAsyncHelpPrintsUsageWithTheDefaultCorporaAtSuccessExitCode` | `--help` prints usage naming both defaults, exits 0, measures nothing | missing default, non-zero exit, a `TRIVIA-FREE:` line | `TriviaFreeCommand.ExecuteAsync` | adequate |
| `ExecuteAsyncMeasuresOneCorpusDirectory`, `ExecuteAsyncMeasuresEveryCorpusDirectoryGiven` | each directory measured, total over all | wrong total; `measured: 1`/`measured: 2` are not tied to their corpus, but the total `3 / 3` pins the sum | same | adequate |
| `ExecuteAsyncClonesAndMeasuresACloneUrl` | a `file://` URL is cloned and measured | wrong total | same, local `git init` | weak: header commit not asserted (finding #1 c) |
| `ExecuteAsyncRejectsACloneUrlThatCannotBeCloned`, `ExecuteAsyncRejectsAMissingCorpusPathBeforeMeasuring`, `ExecuteAsyncRejectsACorpusWithoutACSharpFile`, `ExecuteAsyncRejectsAnUnknownOption`, `ExecuteAsyncTreatsAnOptionLikeArgumentAfterDoubleDashAsACorpusPath` | argument errors exit 2 with the stated message; validation before measuring (empty stdout) | exit 0, missing message, any stdout | same | adequate |
| `ExecuteAsyncPassesAFileWhoseTriviaFreeFormFormatsToTheSameText` (LF, CRLF) | line endings do not fail a file | `passed: 0 / 1` under CRLF | same | adequate |
| `ExecuteAsyncReportsADifferingGapWithItsKindFileAndExample` | a kept blank line is a `blank-missing` gap with the file and the M fragment | pass, missing kind, missing `a=1;b=2;` | same | adequate |
| `ExecuteAsyncWritesThePassRateIndependentlyOfTheCurrentCulture` | rate uses a period under de-DE | `50,0` — `CurrentCulture` flows into the async continuation that writes the total, so the test can fail | same | adequate |
| `ExecuteAsyncRemovesCommentsBeforeFormatting` (4 rows) | comments are removed before both formats | `passed: 0 / 1` or `measured: 0` | same | adequate for its rows; the between-code branch is missing (finding #1 a) |
| `ExecuteAsyncRemovesRegionsOfAFileWithoutOtherDirectivesAndMeasuresIt`, `ExecuteAsyncReportsAFileWithOtherDirectivesSeparately` (4 rows) | both sides of the regions-only boundary | region file excluded; other-directive file measured | same | adequate |
| `ExecuteAsyncLeavesOutTheFilesTheCliSkips` | `bin`, nested `obj`, three generated suffixes are not counted | `files:` above 1 (the left-out files would differ, so the total would also fail) | same | adequate |
| `ExecuteAsyncCountsAFileTheFormatterSkipsAsGenerated` | a generated header is counted as skipped, not measured | `skipped as generated: 0` | same | adequate; the other two skip reasons are untested (finding #1 b) |

## Failure classes dismissed
- FC-001, FC-002 — no guard of a shipped component changes; the tooling predicates are traced under *Guard scope*.
- FC-003 — checked: the regions boundary has both sides; the comment-removal branches and skip reasons do not (finding #1).
- FC-004, FC-005, FC-019, FC-020, FC-021, and the matrices *Trivia in a gap* and *Both sides of a removed token* — the comment remover rewrites trivia only of an in-memory copy that is never written back; its safety net is the token comparison (`CommentRemovalFailed`). Cells constructed: `/* */` on a line with tokens and on its own line, `/** */`, end-of-line `//` under CRLF, a `#region` inside a member, a multi-line `/* */` between tokens — all measured and passed. A directive other than a region excludes the file.
- FC-006, FC-022–FC-027, FC-029, FC-036, FC-045, and the matrices *Tokens that touch*, *Picking the last element*, *Converted type* — no rewrite of user code, no code fix, no rule. The minifier's token-joining question (the FC-006 analogue) is settled by its reparse loop, identical to the harness.
- FC-007–FC-009, FC-018, FC-030, FC-043 — no code fix.
- FC-010–FC-012 — no formatter phase changes; the tool only calls `FormatSyntaxTree`.
- FC-013, FC-014 — no analyzer or formatter behavior changes.
- FC-015, FC-016 — checked under *Policy ownership*; the one restated rule is justified and at parity.
- FC-028, FC-041 — the tool uses only whole-document formatting.
- FC-032 — no compiled shipped component changes; nothing earlier is invalidated.
- FC-033, FC-034 — not a bug fix; no reproduction.
- FC-035 — the expected values were taken from the harness run against this checkout before the implementation existed (`01-test-implementer.md`).
- FC-037 — no text-only claim.
- FC-038–FC-042 — no unsupported shape is declared or checked.
- FC-044 — no guard models a computed result.
- FC-046 — not on the analyzer path. The tool's own costs (`List.IndexOf` per differing gap, a reparse per minifier iteration bounded at 500) run once per file in a measurement of ~33 s over 1,864 files.
- *Tab width across formatter phases*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, *Documentation-comment ownership*, *Parents of the handled node* — no phase, analyzer, ordering fix, or declaration rewrite changes.

## Architecture findings
_None_ beyond the one the implementer reported and the lead decided (`00-lead.md`, decision 4): the CLI's file-selection rule restated in `TriviaFreeCommand.SelectFiles`. I traced parity and found no divergence.

## Hints
- Reading files: the CLI decodes with its own encoding detection and skips a file it cannot decode (`SkippedEncoding`); the tool reads with `File.ReadAllText`, which replaces undecodable bytes and measures the file. Only a non-UTF-8 source with invalid bytes reaches it; the count would differ from what `reihitsu-format` formats by such files.
- `TriviaFreeMeasurement.Compare` reports `Differs` when the normalized texts differ even if every interior gap agrees; such a file would lower the pass rate without being listed anywhere in the report. I could not construct one (leading indentation and blank lines, trailing whitespace lines, CR-only line endings, missing final line break all pass), so this is an observation, not a finding.
- `scripts/trivia-free.sh`'s `--`/`--no-install` handling is byte-identical to `scripts/compile-fixture.sh`'s, which has no wrapper test either; `ApplyFixWrapperPositionalArgumentTests` covers only `apply-fix.sh`.

## Follow-up candidates
_None_ beyond the one in `00-lead.md` (one shared owner for the CLI's file-selection rule).
