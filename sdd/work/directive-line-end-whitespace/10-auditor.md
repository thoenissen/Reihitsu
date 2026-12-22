Role: auditor
Commit: da4470c023efa9029e775cef17c3f7ba76617845
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt. Both issues share one mechanism and one diff, so the tables are written once under *Whole run*. `···` stands for spaces and `→` for a tab at the end of a line.

## thoenissen/Reihitsu#960

Every requirement of the issue holds in the code: the whitespace is removed behind every directive the issue names, a trailing tab included. The dropped goal (message text stays) is decided by maintainer answer 7. Findings 1 to 4 concern the run as a whole.

## thoenissen/Reihitsu#1579

The requirement holds for `#warning`, `#error` in a branch the build does not compile, and skipped text, with the whitespace inside the text kept. Findings 1 to 4 concern the run as a whole.

## Whole run

### Scope

Full audit of `git diff origin/main...HEAD` at `da4470c0`. `origin/main` is `1787428759e21d75d77a30710c2475bdc3072d56`, equal to `git ls-remote origin refs/heads/main`, and merged. The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

The production change itself has no defect I could find. All four findings are about specs and tests.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `sdd/specs/formatter/cleanup.md`, FMT-CLEAN-007; `DirectiveLineEndWhitespaceTests.BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved`, and the blank lines in `FileOfDirectivesOnlyLosesTheWhitespaceBehindEachDirective` | – (check 10) | – | undecided output | On `main`, FMT-CLEAN-007 says that a file with no token besides directives MUST be left unchanged. The formatter removes the blank lines behind the last directive: `#nullable enable⏎#pragma warning restore CS0169⏎⏎⏎` becomes `#nullable enable⏎#pragma warning restore CS0169⏎`, on `main` and on the head alike (both run). So the code contradicted the requirement, and FMT-CLEAN-005 reads the other way: two outputs for one input. The run rewrote the requirement to match the code and added a test that locks the output in. The change doc lists this under *Taken by the author*, and decision 2 of `00-lead.md` accepted it. No unchanged requirement alone, no maintainer answer, and no answered pattern decides it: answer 7 is about whitespace at a line's end, not blank lines. | Ask it as an output question (A: the blank lines go, as today; B: the file stays unchanged) and record the answer in the change doc. Or take the clarification and the blank-line expectations out of the run. |
| 2 | high | `sdd/specs/analyzer/RH5602.md`, RH5602-001 (last sentence of the new paragraph, the `Why:`, and the example line `#pragma foo "a`); `RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests.VerifyWhitespaceAtTheEndOfEveryDirectiveLineIsDetectedAndFixed` | FC-013 | – | undecided output | The run states two things about whitespace inside a directive token's own text: the formatter MUST keep it (FMT-CLEAN-011), and RH5602 MUST report it. The unchanged SHARED-DIAG-010 says that a layout rule whose fix lays code out as the formatter does MUST NOT report a shape that a formatter requirement leaves unchanged. For the unclosed string, SHARED-DIAG-003 also says that nothing inside the text of a string literal is reported, and RH5602-001 itself excludes a run that is part of a literal's text. Counterexample: `#pragma foo "a··` and, under `#if NEVER`, `#:package x··`. After `scripts/format.sh`, `apply-fix.sh --diagnostics-only RH5602` still reports both, so the diagnostic never goes away for a CLI user. The analyzer did this before. New is that the specs demand both sides and a test pins the report. No maintainer answer covers it. Members that hold: a token, a message, skipped text, and a comment, all reported and all removed by the formatter. | Decide the report as an output question: report and add RH5602 as an exception to SHARED-DIAG-010 and -003; or do not report; or let the formatter remove this whitespace too, so nothing is kept. Without an answer, take this class out of RH5602-001 and its test. |
| 3 | medium | `sdd/specs/shared/diagnostics.md`, SHARED-DIAG-003, against RH5602-001 | FC-015 | – | PR-introduced | RH5602-001 now demands a report for whitespace at the end of a `//` comment on a directive's line (`#endif // DEBUG··`). SHARED-DIAG-003 says that a rule MUST NOT report anything inside the text of a `//` comment, and names RH2109 as its only exception. The output is decided (decision 2 of the change doc states that RH5602 reports it), but the shared requirement still forbids it. | Name RH5602 on directive lines as an exception in SHARED-DIAG-003, and add the requirement to the change doc's list. |
| 4 | medium | `CleanupPhaseDirectiveLineEndCostTests.ManyDirectivesInFrontOfOneTokenAreCleanedWithinBudget` and the summary of `_budget` | FC-046, FC-017 | – | PR-introduced | The test cannot fail for the regression it names. In a copy outside the repository, I replaced the per-token cleaning by one `ReplaceTrivia` over all directives, whose cost grows with the square of their number. This test still passed: about 3.5 s for 20,000 directives, against a budget of 5 s. The sibling test failed at 9.9 s, a factor of two, although the catalog asks for a wide margin. The shipped code takes 0.17 s and 0.35 s. `_budget` says that a quadratic replacement "takes far longer", which is not so for the first test. | Raise the count or lower the budget, so both margins are wide. At 40,000 directives the quadratic variant took 15.6 s and 35.8 s, the shipped code 0.4 s and 0.6 s. |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which trivia is a directive to clean (`CleanDirectiveLineEnds`) | every directive in a token's leading trivia, except region and end-region | `RegionFormattingPhase` for region lines in a whole document; FMT-PIPE-028 at node level | The two sets are disjoint. An unpaired region line is a syntax error, so no formatted file has a line neither phase handles | holds |
| Where the content of the line ends (`RemoveWhitespaceAtLineEnd`) | the directive's full text, back over `SyntaxFacts.IsWhitespace` and `IsNewLine` | RH5602: `FormattingTextAnalysisUtilities.GetTrailingWhitespaceStart` (`char.IsWhiteSpace`) | The formatter's set holds every character of the analyzer's, plus U+001A and U+FEFF, as FMT-CLEAN-011 asks | holds |
| Which trivia is cut (`FullSpan.End > contentEnd`, no structure, no line break) | whitespace, message, and `//` comment trivia, inside skipped text too | none | Whitespace in a token's own text is in no trivia and stays | holds; see finding 2 for the analyzer's side |
| Lines a code fix writes back | the target without its leading trivia | FMT-PIPE-018, `KeepParts` (restores nothing behind the cleanup phase) | agree; run with RH5404 on a class and an enum | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Removal of whitespace at a directive line's end | `CleanupPhase.CleanDirectiveLineEnds`; `RegionNamingRewriter` for region lines, as specified | one owner per kind of line |
| Trimming whitespace trivia at a list's end | `TriviaListUtilities.RemoveTrailingWhitespace` and the copies in `squad/deferred/trailing-whitespace-trim-copies.md` | no copy added; the new code works by position inside one directive |
| What RH5602 may report | RH5602-001, SHARED-DIAG-003, SHARED-DIAG-010 | disagree: findings 2 and 3 |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DirectiveLineEndWhitespaceTests`, all but the next two rows | exact output for every place the compiler keeps the whitespace | any other character in the output, a second pass that changes something, LF or CRLF alone | `AssertRuleResult` | adequate |
| ... `BlankLinesBehindTheLastDirective...`, `FileOfDirectivesOnly...` | the blank lines behind the last directive go | the same | `AssertRuleResult` | strong enough, but the expected value is undecided: finding 1 |
| ... `EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace` | only the cleanup phase removes it | another phase's output without it | `ObservedPipeline` | adequate |
| `ReihitsuFormatterNodeDirectiveLineEndTests` (4) | the boundary at each entry point | a changed line around the target, a cleaned region line | entry point, two passes, LF and CRLF | adequate |
| `CleanupPhaseDirectiveLineEndCostTests`, one token | linear cost | a quadratic replacement over 5 s | `CleanupPhase.Execute` | too weak: finding 4 |
| `CleanupPhaseDirectiveLineEndCostTests`, a member each | linear cost | the same | `CleanupPhase.Execute` | detects it, with a narrow margin: finding 4 |
| RH5404 (3) and RH5205 (1) fix tests | the fix's exact result | any other text | `VerifyCodeFixWithEndOfLine` | adequate |
| RH5602 formatter test | formatter output is free of the diagnostic | a diagnostic left | `VerifyFormatter` | adequate for the lines it holds; the kept class is finding 2 |
| RH5602 analyzer tests (2 new, 1 tagged) | every directive line is reported and fixed | a missing or extra span | `Verify` | strong enough; the unclosed-string line is finding 2 |
| `WhitespaceBehindAnEndIfThatEndsTheFileIsRemoved` | the `#endif` loses it, disabled text keeps it | any other text | `AssertRuleResult` | adequate |

### Runs

- `scripts/format.sh`, twice, over 97 fixtures: about 60 forms of directive lines, active and inactive (unclosed strings and character literals, `/*` in skipped text, bare `#!`, `#:`, `#error`, `#r`, `#line`, tabs, U+00A0, U+200B, U+2028, U+0085, a byte order mark, directives between using directives, in a collection, in a method body, and at the end of the file), most of them under LF and CRLF. The second pass changes nothing, and no whitespace is left outside a token's own text and disabled text.
- `scripts/apply-fix.sh RH5404` on a class and an enum: `fixed` in one iteration under LF and CRLF, with the lines around the target unchanged.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd"`: 62 passed.

### Failure classes dismissed

- FC-001, FC-002, FC-003 — the guards are in *Guard scope*; region lines, disabled text, literals, and comments behind code are tested on the other side.
- FC-004, FC-005, FC-019 to FC-021, and the gap and removed-token matrices — no token, comment, or directive is moved or dropped, and no line is joined.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-044, FC-045 — the change touches only whitespace trivia, message text, and comment text in directives, and rebuilds no code token.
- FC-007 to FC-009, FC-030 — no code fix changes; RH5404 and RH5205 converge, and the wider result is maintainer decision 3.
- FC-010, FC-011, FC-012 — the second pass is a no-op under LF and CRLF; one backward scan, no loop until stable; no other phase writes this whitespace.
- FC-014 — RH5602 is the matching rule.
- FC-016, FC-027, FC-028 — every place the whitespace stands, nested conditional groups, and every entry point were run or are tested.
- FC-031 — the changed summaries describe the code; `KeepParts` and `TokenRewriter` still hold.
- FC-032, FC-037 — the build and tests of 06 are newer than the last C# change; no text-only claim.
- FC-033 to FC-035 — the tests hold the issues' shapes, and their expected values come from the spec examples.
- FC-038 to FC-043 — no shape is declared unsupported. The tab-width, type, anchor, ordering, documentation-comment, elastic-trivia, and last-element matrices do not apply.
- FC-046 for production code — the time grows linearly up to 40,000 directives.

### Architecture findings

_None._ Findings 2 and 3 are disagreements between an analyzer's spec and the shared specs, which `squad/findings.md` does not count as architecture findings by themselves.

### Hints

- The summary of `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` names three places; the test also covers a fourth, skipped text.

### Follow-up candidates

_None._
