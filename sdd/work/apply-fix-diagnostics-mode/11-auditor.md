Role: auditor
Commit: aafb22203b609ec14c4dd694aa69318d4b77b0a4
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers repair round 1 only, as a delta against `a7d42ce` (audit 1, 06-auditor.md). Head `aafb222` is checked out with a clean tree. `git ls-remote origin refs/heads/main` returns `4e53486`, which is an ancestor of the head. The compiled repair is `6d73a08` (three tests) and `ea81e2d` (`FixtureRunner.AnalyzeAsync` with the new `GetDefaultReportDiagnostic`, one doc line in `CodeFixRunCommand.cs`, and `scripts/README.md`). The rest of `a7d42ce..aafb222` is handovers and lead notes. This matches 07 to 10. `scripts/lane-check.sh tooling` gives `confirmed`. The repair stays in the files the run already changed, and no spec covers the tooling, so the scope did not grow and this is a delta audit. Evidence from audit 1 for code the repair did not touch is reused unchanged.

Executed (fixtures under `/tmp/audit11`):
- `--diagnostics-only RH7305A` on the RH7305A-001 input with `[SuppressMessage("Organization", "RH7305A")]` on the class gives `no-diagnostic` on both arms. The control fixture, whose attribute names `RH9999`, lists `Example.cs(2,16)-(2,23)` on both arms. A leading `#pragma warning disable RH7305A` gives `no-diagnostic`. So the README's suppression sentence holds.
- `--diagnostics-only RH4009` and `--diagnostics-only RH8402` on `namespace Not.Allowed { internal class C { } }`: both give `0 diagnostic(s), 2 no-diagnostic` (finding #4).

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | `AnalyzeAsync`, the one analysis path of both modes, sets the requested ID in `SpecificDiagnosticOptions` before `WithAnalyzers`. `ExecuteAsyncListsTheDiagnosticsOfARuleDisabledByDefault` asserts that the descriptor is disabled by default, then checks the exact line under LF and CRLF and the summary. 07 observed it fail before `ea81e2d`. Members that held in audit 1 still hold: enabled rules are unchanged, because they are set to the severity they already had, and suppression by pragma and by `[SuppressMessage]` still works (runs above). `WithOptions` keeps the same syntax trees, so the code-fix mode's diagnostic locations still belong to the provider's document. The compile checks (`GetErrorDiagnosticsAsync`) build their own compilation and are unaffected. |
| 2 | closed | The RH2009 test computes its expected message with `string.Format` from the descriptor's `MessageFormat` and the values the test author derived (21, 15), and asserts that the format holds `{0}` and `{1}` and the output holds neither. A title or an unformatted format therefore fails. The RH3207 test pins `(3,15)-(4,14)` under both endings, so an end line copied from the start line fails. |
| 3 | closed | The `options` doc of `ExecuteCoreAsync` now names all four elements. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `scripts/README.md`, *Diagnostics only*, the new line after the status table | FC-016 | – | PR-introduced | The line says that a rule whose input comes from outside the C# file "reads `no-diagnostic` whatever the fixture holds", and names RH0001, RH0002, and RH2109 as if the list were complete. Two more rules belong to the class and are missing. RH4009 registers its node action only when the configuration file sets `Naming.AllowedNamespaceDeclarations`, and RH8402 registers its tree action only when the configuration file sets copyright text. The ad-hoc project has no additional files, so both rules read `no-diagnostic` on any fixture (runs above). A role that reads this README would take that result for "the fixture does not reproduce", the false premise the mode exists to prevent. The class, found with `rg "ConfigurationManager\.\|\.AdditionalFiles\|DocumentationMode.None" src/Reihitsu.Analyzer`: RH0001, RH0002, and RH2109 are named and hold. RH4009 and RH8402 are missing. `ConfiguredLimitUtilities` (RH2009 and the other limit rules) falls back to defaults and still reports, so it is not a member. Documentation only; it reaches no compiled behavior. | State the class by its cause, as rules that need the Reihitsu configuration file or another additional file, or the project's documentation mode. Name all five rules, or none. |
| 5 | low | `src/Reihitsu.Tooling/FixtureRunner.cs` `GetDefaultReportDiagnostic`; the sentence "at its default severity" in the `AnalyzeAsync` summary and in `scripts/README.md` | – (dead branch) | – | PR-introduced | Every descriptor the resolver can return comes from `DiagnosticAnalyzerBase`, the only `new DiagnosticDescriptor(` site in `src`, which hard-codes `DiagnosticSeverity.Warning`. The resolver loads analyzers only from that assembly. So the `Error`, `Info`, and `Hidden` arms and the `FirstOrDefault(DiagnosticSeverity.Warning)` fallback serve no input. No output reads the chosen severity either: `FormatDiagnostic` prints no severity, and the code-fix mode does not branch on it (`rg Severity src/Reihitsu.Tooling` finds only the parse and compile error checks, which use other compilations). The 23-line method chooses a value nobody can observe. Only the enabled state matters. | `SetItem(diagnosticId, ReportDiagnostic.Warn)` and delete `GetDefaultReportDiagnostic`. Say "turned on" (as a warning) in the summary and the README instead of "at its default severity". |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which ID the analysis turns on | the requested `diagnosticId`, as an exact key in `SpecificDiagnosticOptions` | `CodeFixTargetResolver` (`descriptor.Id == diagnosticId`, ordinal) and `SelectDiagnostics` (ordinal ID equality) | The same string reaches all three. Resolution already proved that a descriptor has exactly this ID | holds |
| Whether a fixture's suppression still applies | Pragma and `[SuppressMessage]` in the fixture | Roslyn's suppression, applied after the report setting | Kept (runs above) | holds |
| `Reported` or `NoDiagnostic` | `diagnostics.IsEmpty` after the requested ID is turned on | The descriptor's enabled-by-default flag | Agree now. Rules whose input is not in the fixture still read `NoDiagnostic` by design, and the README documents them (finding #4) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The report setting of the requested ID | `FixtureRunner.AnalyzeAsync` only (`rg "SpecificDiagnosticOptions\|WithOptions\(" src/Reihitsu.Tooling`). `CreateDocument` owns the separate generated-code global config | one owner, on the path both modes share |
| Everything else in audit 1's table | unchanged by the repair | as in 06-auditor.md |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ExecuteAsyncListsTheDiagnosticsOfARuleDisabledByDefault` | A disabled-by-default rule is listed under both endings, and the summary counts it | `no-diagnostic` (observed before the fix), a wrong span, or a wrong count. The precondition assert keeps the test meaningful if the descriptor changes | `ExecuteAsync`, whole-line equality, count 2, exact summary | holds. The `DoesNotContain("RH7305:")` assert cannot fail through this repair, because the resolver never runs RH7305 for RH7305A, but it is harmless |
| `ExecuteAsyncListsTheFormattedMessageOfARuleWithMessageArguments` | The message is the formatted message format with the diagnostic's arguments | Title, unformatted format, or wrong arguments | Expected message built from the descriptor format and the values the test author computed (FC-035 holds) | holds |
| `ExecuteAsyncListsASpanThatCrossesALineWithItsEndLine` | The end line and end column come from the span's end under LF and CRLF, and the fixture is not written | End line equal to the start line, a CRLF column offset, or a changed file | whole-line equality, count 2, file read | holds |
| — (code-fix mode with a disabled-by-default rule) | — | — | — | Not a gap. No shipped rule is both disabled by default and fixable, so no caller reaches it (`sdd/policy.md`, *Supported inputs*). The existing code-fix tests (309 passed, 08 and 09) cover the shared call for enabled rules |

## Failure classes dismissed
- FC-001, FC-002, FC-003: see *Guard scope*. The new setting uses the same key as the resolver and the filter, and both sides of the enabled-by-default boundary are pinned: RH7305A, and the enabled rules of the existing tests.
- FC-015: one owner of the report setting.
- FC-031: the summaries of `AnalyzeAsync` and `GetDefaultReportDiagnostic` and the `options` doc describe the new code. Finding #5 only changes their wording if it is taken.
- FC-032: the cleaner's Release build and tooling run (`3c32f0d`) postdate the last compiled change (`ea81e2d`).
- FC-033: every new test runs both endings, and the multi-line span is pinned under CRLF.
- FC-035: expected messages come from descriptors and from values the test author computed, not from the runner.
- FC-044: the mode reads the compiler's suppression result and models none of it.
- FC-004 to FC-014, FC-018 to FC-030, FC-036 to FC-043, FC-045, FC-046, and every class matrix: no analyzer, code fix, or formatter phase changed, and the runner rewrites no source in this mode. As in 06-auditor.md.
- FC-034: not a bug fix.

## Architecture findings
_None._

## Hints
- Finding #4's class is the hint from audit 1. That hint's enumeration named only RH0001, RH0002, and RH2109, and the repair copied the list. Whoever repairs #4 should state the cause rather than a list, so a future configuration-gated rule is covered too.

## Follow-up candidates
_None._
