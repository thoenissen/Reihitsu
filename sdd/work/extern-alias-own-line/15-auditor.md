Role: auditor
Commit: f355aa56e0fb56428751baa168258e1877e1004e
Verdict: pass, text cleanup

No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

## Scope

Head `f355aa56e0fb56428751baa168258e1877e1004e`, base `a28f32e819c3a01e88d4c496f328296c84ab5950` (`git ls-remote origin refs/heads/main` agrees, and it is the merge base). Repair delta against `3ceef1ce8fba660cf4dfab9ec934ad27760e1d2a`: `HasAliasKeyword`, its three uses, 7 test methods, one cost test, RH5119-001 and RH5119-005, and the change doc. The scope did not grow: two production files, both already part of the run. `scripts/lane-check.sh behavior-change`: confirmed.

Previous findings: none (`09-auditor.md` passed). Its two hints are carried out: the first by batch 3, the second by the corrected sentence of the change doc.

Executed: a harness outside the repository against the Release assemblies built after `473bc81`: the analyzer and each offered fix on 39 RH5119 and 2 RH5114 inputs, the fixes under LF and CRLF. Every fix changed only whitespace. Not re-run: the build and the focused tests of the implementer, the cleaner, and the spec checker.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/analyzer/RH5119.md`, RH5119-005, last sentence of the statement; the same sentence in the change doc, *Incomplete directives* ("A directive that has the keyword is one, also without a name.") | FC-002 | – | PR-introduced | The sentence says without a qualifier that a directive with its `alias` keyword is an extern alias directive "also when its name or its own semicolon is missing", so with RH5119-001 it demands a diagnostic in a file as well. In a file the parser makes no directive node of an incomplete one, and nothing is reported. Members, all run: block namespace and file-scoped namespace, name missing or semicolon missing — reported, as stated; file, `extern alias X; extern alias ;` and `extern alias X; extern alias Y` (at the end of the file, and with a class behind it) — not reported, against the wording | Bind the sentence to what the parser keeps, such as "inside a namespace, where the parser keeps it". The code stays |
| 2 | low | `sdd/specs/analyzer/RH5119.md`, RH5119-005, "Wherever this spec or SHARED-USING-010 names an extern alias directive, such an `extern` is not one" | FC-002 | – | PR-introduced | SHARED-USING-010 also names an extern alias directive as the element that a *using* directive shares its line with (the RH5114 fix). The sentence therefore takes `namespace N; extern X; using System;` out of the requirement, although RH5114 reports it and its fix writes that indentation (run), and decision 9 of `00-lead.md` leaves RH5114 as on `main` | Name the RH5119 fix only: "or, for the fix of RH5119, SHARED-USING-010" |

Both are text only: the code does what the maintainer decided and every example shows, no test expects anything else, and the suggested changes touch no diagnostic, fix, or rule metadata. On #1: batch 3 was asked for directives inside a namespace. The reason recorded for its 1A, that the compiler reports the error and the directive is reported once it is complete, holds for a file as well. Reporting there instead would be a new output and an output question.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a parsed directive counts: `HasAliasKeyword` | The `alias` keyword token of the node, present or missing | None elsewhere. RH5114, `TargetAttributePlacementAnalyzerBase`, and `MemberLineStartRewriter` ask `EndsHeaderElement` only | They differ on purpose for `extern X;` (decision 9); all such inputs hold a syntax error | ok |
| Whether a directive is reported: `StartsOnLineOfPreviousElement` | As before, plus the keyword of the directive and of the directive whose semicolon stands in front | The fix's guard calls the same method | Same owner. The semicolon condition is unchanged, so a missing one in front reports nothing | ok |
| Which line gives the indentation: `GetFirstDirective` | The scope's directives up to the first with the keyword | The analyzer's `HasAliasKeyword` | Same owner. It always finds one, because the reported directive has the keyword | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether an `extern` is an extern alias directive | `HasAliasKeyword` in the RH5119 analyzer, used by its fix; no other `AliasKeyword.IsMissing` under `src/` | one owner |
| Which token ends a header element; indentation of a split-off directive | Unchanged since `3ceef1c` | one owner each |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoDiagnosticBehindADirectiveWithoutItsSemicolon` | RH5119-001, both namespace forms | Any diagnostic | `Verify`, exact set | adequate |
| `NoDiagnosticForExternWithoutTheAliasKeyword`, `NoDiagnosticBehindAnExternWithoutTheAliasKeyword` | RH5119-005: the `extern` itself, and the directive behind it | Any diagnostic; 7 of the 8 rows failed before the change | `Verify`, exact set | adequate |
| `DirectiveBehindADirectiveThatFollowsAnExternWithoutTheAliasKeywordIsMoved` | Only the element directly in front counts | `Y` reported, `Z` not reported, or another text | `VerifySingleFix`, LF and CRLF, raw text | adequate |
| `IncompleteDirectiveWithTheAliasKeywordIsMoved`, `DirectiveBehindADirectiveWithoutANameIsMoved` | The other side of the boundary (FC-003) | No diagnostic, or another text | same | adequate |
| `IndentationIsNotTheOneOfAnExternWithoutTheAliasKeyword` | The first directive with the keyword decides; the third row is the other side | Another indentation | same | adequate |
| `RegisteringTheFixBehindManyExternsWithoutTheAliasKeywordGrowsLinearly` | Registration does not walk the block | A ratio above 20; `11-test-implementer.md` records 43 for such a walk | `LinearCostVerifier`, asserts the number of actions | adequate for registration, which is what its name and summary state; the application is the first hint |

The three older cost tests keep their inputs, bounds, and expected counts; only the way the source is passed changed.

Visible output (check 10): decided. The first two inputs of the change doc's item 6 are batch 3, 1A and 2B. The others follow the reason of 2B with one output each and are recorded as decision 7 in `00-lead.md` and under `Decisions` in the change doc. The rule page is unchanged and still correct.

## Failure classes dismissed

- FC-001, FC-003, FC-015, FC-016 — see *Guard scope*, *Policy ownership*, and *Assertion adequacy*. Sibling shapes run: `extern static void M();`, `extern partial class`, `extern;`, `extern extern alias Y;`, a misspelled, an escaped, and a wrongly cased keyword, a word in front of the keyword — nothing is reported for them or directly behind them.
- FC-004, FC-005, FC-019 to FC-021 — the edited gap and its guard are byte-identical to `3ceef1c`.
- FC-006, FC-009, FC-018, FC-022 to FC-025, FC-028 to FC-030, FC-036, FC-045 — as in `09-auditor.md`: no node is built, renamed, or formatted, no type is read, and an offered action always inserts a line break.
- FC-007, FC-008, FC-026 — each fix silences its diagnostic in one application (run); the edits stay disjoint gaps found by position.
- FC-010 to FC-014 — no formatter code changes; the change only removes diagnostics.
- FC-017 — see *Assertion adequacy*. FC-027 — nested, block, and file-scoped namespaces and an `extern` over two lines run.
- FC-031 — the summaries of `HasAliasKeyword`, `StartsOnLineOfPreviousElement`, and `GetFirstDirective` describe the code.
- FC-032 — no compiled change after `473bc81`; the cleaner and the spec checker ran on it. FC-033, FC-034 — not a bug fix. FC-035 — the values come from the spec's examples; `11-test-implementer.md` names the one changed after a run and why. FC-037 — no comment-only claim.
- FC-038 to FC-043 — no shape is declared unsupported. FC-044 — the guard reads whether a token is missing and models nothing.
- FC-046 — the analysis and the registration read one or two directives per call; for the application, see the first hint.
- Check 11 — the filter in `GetFirstDirective` is one condition on a missing token, a cheap check as `sdd/policy.md` allows; withholding the fix would need the same condition.

## Architecture findings

_None._

## Hints

- **Applying the fix walks the leading `extern`s without the keyword.** `GetFirstDirective` runs once per applied fix. With 500, 1000, and 1500 lines of `extern X;` in front of as many directives on one line, applying every action one by one took 1.2, 4.3, and 11.1 s, against 0.6, 2.4, and 4.8 s with `extern alias X;` lines, where the walk ends at the first (one warmed-up, noisy run). The host's own part already grows quadratically, so the walk adds a factor of about two and no new growth. Not a finding: it takes over a thousand such lines in one block, each a compiler error.

## Follow-up candidates

_None._
