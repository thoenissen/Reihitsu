Role: test implementer
Commit: 113f9246 (production code as audited at da4470c)
Verdict: #960: tests written; #1579: tests written

Repair round 2: the changed requirements of `11-spec-author.md`, and finding 4 and the hint of `10-auditor.md`. Where this file differs from `04-test-implementer.md`, this one holds; every test it does not name is as described there. Both issues share the requirement, so the tables are written once. No intended fix or hoped-for verdict was in the prompt.

Abbreviations as in 04: DLE = `Formatter.Test/Regression/Cleanup/DirectiveLineEndWhitespaceTests`, COST = `Formatter.Test/Unit/Cleanup/CleanupPhaseDirectiveLineEndCostTests`, 5404 = `Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`.

## Tests

"Fails" means: on the whitespace in a token's own text and on nothing else, read from the logged expected and actual texts. A row stops at its first mismatch, so its later whitespace variants and CRLF have not been observed yet.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| DLE `WhitespaceAtTheEndOfADirectivesTokenTextAndOfTheMessageBehindAShebangIsRemoved` (was `WhitespaceInsideTheTextOfADirectivesTokenStays...`; spec example) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceAtTheEndOfALiteralThatIsNotClosedIsRemoved` (was `WhitespaceInsideAStringThatIsNotClosedStays`; 12 rows, each with spaces, a tab, and both) | FMT-CLEAN-004, FMT-CLEAN-011 | `AssertRuleResult` | fails, except the row `Character literal` |
| DLE `WhitespaceAtTheEndOfEveryInactiveDirectiveIsRemoved`, 4 new rows: `#:`, `#:package x`, `#:package  x "a`, `#pragma foo "a` | FMT-CLEAN-011 | `AssertRuleResult` | fail, except `#:` |
| DLE `WhitespaceAtTheEndOfEveryActiveDirectiveIsRemoved`, new row `#pragma foo "a  "`: the spaces inside a closed string stay | FMT-CLEAN-011; FC-003 | `AssertRuleResult` | passes |
| DLE `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved`, also behind `#pragma foo "a`; its summary names every place now (audit hint) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceBehindADirectiveThatEndsTheFileWithoutALineBreakIsRemoved`, new row `#pragma foo "a` | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace`, new line `#pragma foo "a→` | FMT-CLEAN-011, FMT-TAB-002, FMT-TAB-003 | `ObservedPipeline` | fails, for the output of `CleanupPhase` only |
| DLE `BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved` (fixture is the new spec example, with a blank line between the directives) | FMT-CLEAN-007 | `AssertRuleResult` | passes |
| 5404 `FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration` | FMT-CLEAN-011, FMT-PIPE-018, FMT-PIPE-037, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5602CodeMustNotContainTrailingWhitespaceFormatterTests.VerifyFormatterRemovesWhitespaceAtTheEndOfDirectiveLines`, new lines `#:package x` and `#pragma foo "a` | FMT-CLEAN-011, RH5602-001; FC-013 | `VerifyFormatter` | fails |
| `RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests.VerifyWhitespaceAtTheEndOfEveryDirectiveLineIsDetectedAndFixed` (tag added only) | RH5602-001, SHARED-DIAG-003 | `Verify` | passes |
| COST `ManyDirectivesInFrontOfOneTokenAreCleanedAtLinearCost`, `ManyDirectivesInFrontOfAMemberEachAreCleanedAtLinearCost` (were `...WithinBudget`; LF only) | FMT-CLEAN-011; FC-046, FC-017 | `CleanupPhase.Execute` | fail on the output, before the time is asserted, because a third of the lines are `#pragma foo "a` |

## Cost tests (finding 4)

A higher count with an absolute budget separated the variants on an idle machine only: at 40,000 directives and 5 s, the linear phase took up to 4.5 s with eight busy processes on the four cores. Each test therefore compares the time for one file of 40,000 directives with the time for 100 files of 400, measured right before it, and accepts a ratio of up to 7. `_budget` and its wrong summary are gone.

Measured in a copy outside the repository, whose phase also trimmed `#pragma foo "a`, so the output was right:

| Variant | One token: time, ratio | A member each: time, ratio |
|---|---|---|
| Linear (the shipped walk), idle, 2 runs | 0.44 to 0.52 s, 0.7 | 0.65 to 0.70 s, 0.9 to 1.1 |
| Linear, eight busy processes on four cores, 3 runs | 0.90 to 1.02 s, 0.8 to 1.2 | 1.51 to 1.74 s, 1.2 to 1.4 |
| One `ReplaceTrivia` over all directives (the auditor's), idle | 16.4 s, 39 | 32.2 s, 58 |
| The same, under the load above | 21.3 s, 31 | 39.1 s, 47 |
| One `SyntaxTriviaList.Replace` per directive, idle | 154 s, 122 | 0.72 s, 1.8 (linear in this shape) |

The two tests together take 4 to 5 s on the linear phase, idle, and 10 to 11 s under the load. They still run in parallel with the default run, as the precheck cost tests do, so they are not in the `Cost` category.

## Not covered, and why

- **Token text at the other node-level entry points**: the same `CleanupPhase` call as 5404; `ReihitsuFormatterNodeDirectiveLineEndTests` holds each entry point.
- **RH5602 on `#:package x` in the analyzer test**: the parity test above reports it (marker 6).
- **Inactive `#line 5 "a`, `#r "a`, `#load "a`, `#if "a`**: the compiler reports an error, so the CLI skips the file (11-spec-author).
- **Fix All**: no code fix changes.

## Observations

- Two members 11-spec-author lists as kept today already lose the whitespace: `#pragma foo 'a` and an inactive `#:` without content. Their rows pass and stay as the other side.
- Focused runs: Formatter 25 failed, 52 passed; Analyzer 3 failed, 197 passed; Architecture 367 passed.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
