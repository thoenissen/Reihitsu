Role: test implementer
Commit: 6a136c21267797bddf0c7e37af230ac6696e5cc1
Verdict: tests written

Repair round 2: decisions 8 and 9, findings 1 and 2 of `13-auditor.md`. No production code changed. Every expected text comes from an example of SHARED-BRACE-003, from `14-spec-author.md`, or by hand from the requirements named.

**Red now: 18 test cases** — 16 of 438 in the analyzer classes below and the two cost tests. Everything else passes.

## Findings for the lead

**A. Roslyn's batch fixer is itself quadratic here, also for RH5123, which decision 9 leaves on it.** Measured in a scratch worktree (Release, LF), time of one Fix All on 8 times the input relative to the base input; 8 is linear, 64 quadratic:

| Fix All | Base to large | Processor time | Ratio (processor / wall clock) |
|---|---|---|---|
| RH5123, batch fixer | 100 to 800 sections | 48 ms to 3.1 s | 63.5 / 57.5 |
| RH5405, batch fixer, one method | 75 to 600 bodies | 55 ms to 1.6 s | 29.8 / 19.3 (CRLF 34.6 / 29.6) |
| RH5405, batch fixer, many methods | 75 to 600 bodies | 97 ms to 4.3 s | 43.9 / 43.8 |
| RH5405, document order (this tree), many methods | 75 to 600 bodies | 232 ms to 9.6 s | 41.3 / 47.4 |

So a linear time test for RH5123 would be red under decision 9. I did not write one: the RH5123 test checks the mechanism the auditor measured, and it passes with the batch fixer. If RH5123 is to be linear too, it needs a time test like the two for RH5405; the lead decides.

**B. The cost tests hold the brace rules to decision 9 literally ("linear in the reported bodies").** A Fix All that takes every change from the starting document, but still runs the two walks `TryCreateChanges` makes over the whole document for each body (`LineEndingUtilities.DetectEndOfLine(root)`, `SyntaxTriviaUtilities.SplitsDirectivePair(root, …)`), stays red: ratio 40 to 45. With each walk made at most once per document, it is green: ratio 3 to 12. These are measurements of throw-away variants, not a design.

## Tests

All layout tests run under LF and CRLF. *red* was seen on this commit.

Changed — asserted the earlier decision 6. The three `FixAllMovesTheLabelsOfNestedSwitchesBehindTheBodiesInDocumentOrder` asserted that Fix All also wraps the body in front of `case 6:` and moves that label. They are replaced, on the same inputs, by `FixIsWithheldForALabelBehindTheBodyWhoseColumnAnotherFixCanChange`. No other test asserted decision 6.

`RH5405BracesMustNotBeOmittedNeighboringFixTests.cs` (new: `RH5405BracesMustNotBeOmittedAnalyzerTests` would exceed the 3,000 lines of RH2111)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForALabelBehindTheBodyWhoseColumnAnotherFixCanChange` (example 1) | SHARED-BRACE-002, SHARED-BRACE-003, SHARED-FIX-002 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | red: the fix is offered, no diagnostic stays |
| `FixIsWithheldForALabelBehindTheBodyInASwitchBehindALambdaInItsHeader` (example 2) | SHARED-BRACE-002, SHARED-BRACE-003, SHARED-FIX-002 | same | red, same reason |
| `FixIsWithheldForALabelBehindTheBodyWhenOtherCodeStartsTheLineOfTheBrace` (7 rows: statement, block, loop header, comment in front of `switch` and of `{`, later header line, label above behind a comment) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | red: an action is offered |
| `FixIsOfferedForALabelBehindTheBodyWhoseColumnNoOtherFixCanChange` (example 3) | SHARED-BRACE-002, SHARED-BRACE-003, RH5122-004 | `VerifyFixAllInOneIterationWithEndOfLine` | passes: the other side |
| `FixIsOfferedForAStatementBehindTheBodyInASwitchBehindOtherCode` | SHARED-BRACE-002, SHARED-BRACE-003 | `VerifyCodeFixWithEndOfLine` | passes: the other side |
| `FixAllWrapsBodiesThatEndAtOneTokenInTheSameColumn`, `…InDifferentColumns` | SHARED-BRACE-002, SHARED-FIX-002, SHARED-FIX-003; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | pass on this tree; red with the batch fixer |
| `FixAllMovesAStatementBehindBodiesThatEndAtOneTokenOnce` | same | same | same |
| `FixAllMovesALabelBehindBodiesThatEndAtOneTokenOnce` | same, and RH5122-004 | same | same |
| `FixAllCorrectsEveryDiagnostic` (inherited) | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | passes |

Other classes

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5406…AnalyzerTests`, `RH5407…AnalyzerTests`: `FixIsWithheldForALabelBehindTheBodyWhoseColumnAnotherFixCanChange` | SHARED-BRACE-002, SHARED-BRACE-003, SHARED-FIX-002 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | red, as above |
| `RH5406…AnalyzerTests.FixAllWrapsBodiesThatEndAtOneToken` (three bodies) | SHARED-BRACE-002, SHARED-FIX-002, SHARED-FIX-003; FC-008, FC-027 | `VerifyFixAllInOneIterationWithEndOfLine` | passes; red with the batch fixer |
| `RH5407…AnalyzerTests.FixAllWrapsBodiesThatEndAtOneTokenInFrontOfTheElseOfTheOuterOne` | SHARED-BRACE-002, SHARED-FIX-002, SHARED-FIX-003; FC-008 | same | passes; red with the batch fixer |
| `EmbeddedStatementRuleOrderTests.LabelThatWithholdsTheBracesOfTheBodyInFrontOfItGetsOneLayoutInEveryOrder` | RH5122-004, SHARED-BRACE-003; FC-012 | both orders of the Fix Alls of RH5122 and RH5405 | passes, and must stay green: the RH5122 fix releases the brace fix |
| `RH5123…CodeFixTests.FixAllRegistersNoFixOnAChangedDocument` | FC-046, no tag | `RecordingCodeFixProvider` (new) | red: 19 of 20 fixes are registered on a changed document |
| `EmbeddedStatementRuleCostTests.FixAllOfBodiesInManyMethodsGrowsLinearly`, `…FixAllOfBodiesInOneMethodGrowsLinearly` (75 and 600 bodies) | FC-046, no tag | `LinearCostVerifier`, `Cost` category | red: ratios 42.6 / 47.7 and 30.6 / 36.5, bound 20 |

New helper on `AnalyzerTestsBase<TAnalyzer, TCodeFix>`: `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` — Fix All and the single fixes give one text, the marked diagnostics stay, and no fix is offered on the result.

Checks of the tests, in the scratch worktree (deleted):

- With a throw-away guard for the three conditions of SHARED-BRACE-003, the provider of this tree for the brace rules, and the batch fixer for RH5123: all 438 cases pass, so the fixtures are satisfiable.
- With the same guard and Roslyn's batch fixer for the brace rules: exactly the six tests of bodies that end at one token fail (12 cases).
- Cost tests on a linear variant: 1 to 2 s each on an idle machine, 1 to 5 s with eight busy loops on four cores. The deciding ratio, the lower of the two, was at most 11.8 in six runs, four of them loaded. On quadratic code they take 25 to 68 s to fail.
- The RH5123 test counts registrations and measures no time, so load cannot change it.
- `scripts/test.sh --project architecture`: 375 pass.

## Scenarios (bug fix)

_N/A._

## Not covered, and why

- **Fix All cost of RH5406 and RH5407:** one call site. `rg "GetFixAllProvider" src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs` gives one `sealed override`, which the three providers inherit.
- **The seven rows and the lambda input for RH5406 and RH5407, and every label kind:** the same base decides them for all three rules; RH5406 and RH5407 each have example 1. `FixPutsEveryKindOfLabelBehindTheBodyInTheColumnOfTheLabels` pins the label kinds. If the guard is not in the base, these cells need tests per rule.
- **An attribute list in front of the `switch`:** the compiler rejects it on a statement.
- **The line of the `{` starts with `switch`:** pinned by `FixPutsALabelBehindTheBodyInTheColumnOfTheLabels`.
- **The result of Fix All of RH5123:** pinned by `FixAllMovesTheFirstStatementsOfNestedSwitches` and the inherited scenario; both pass with the batch fixer. Finding 2 is a comment; no test reads it.
- **Cost of many labels behind bodies, or of a deep nest of bodies that end at one token:** rare; RH5122 reports the first.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5123First|FullyQualifiedName~EmbeddedStatementRuleOrder|FullyQualifiedName~RH5405Braces|FullyQualifiedName~RH5406Braces|FullyQualifiedName~RH5407Use"
scripts/test.sh --project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCostTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
