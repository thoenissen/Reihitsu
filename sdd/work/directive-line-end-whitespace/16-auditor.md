Role: auditor
Commit: dc91cfe501bafe5c7c5aec945c6cc7d7bff6da45
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt. Both issues share one mechanism and one diff, so the tables are written once under *Whole run*. `<FEFF>` stands for the invisible character U+FEFF, `···` for spaces at the end of a line.

## thoenissen/Reihitsu#960

The issue's requirement holds. Findings 5 and 6 concern the run as a whole; finding 5 reaches directives this issue names (`#define`, `#if`, `#pragma warning`).

## thoenissen/Reihitsu#1579

The requirement holds. Findings 5 and 6 concern the run as a whole.

## Whole run

### Scope

Repair delta `da4470c0..dc91cfe5` outside `sdd/work/`. `HEAD` is `dc91cfe5`; `origin/main` is `1787428759e21d75d77a30710c2475bdc3072d56`, equal to `git ls-remote origin refs/heads/main`, and merged. The delta is what 11 to 15 describe. `scripts/lane-check.sh behavior-change`: confirmed. The scope did not grow: the changed requirements carry out the answers to the second batch.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Answered (A) and recorded as decision 4 of the change doc; FMT-CLEAN-007, its new example, and the tests agree with it |
| 2 | closed | Answered (A) and recorded as decision 5. The formatter now removes the whitespace in every member the finding listed (unclosed string, inactive `#:package x`), and RH5602-001 states no exception any more |
| 3 | closed | SHARED-DIAG-003 names RH5602 on directive lines, and the change doc lists the requirement |
| 4 | closed | The tests compare a ratio: the linear phase gives 0.7 to 1.4 and the quadratic variant 31 to 58, against a bound of 7 (measured in 12); `_budget` and its summary are gone. Both tests pass here |
| Hint | closed | The summary names every place now |

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | high | `CleanupPhase.RemoveWhitespaceAtLineEnd` (the filter of `tokensAtLineEnd`), `CleanupPhase.TrimEnd(SyntaxToken)` and its summary | FC-016, FC-031 | – | PR-introduced | The formatter throws when a directive line ends in an identifier with U+FEFF directly behind it. The compiler reads that character as part of the identifier's text, `SyntaxFacts.IsWhitespace` calls it whitespace, so the token is picked, and `SyntaxFactory.Token` rejects the kind `IdentifierToken`. The summary's claim that only a string literal token can end in whitespace is wrong. Counterexample: `#pragma warning disable CS0169<FEFF>⏎⏎class C⏎{⏎    int _x;⏎}`. `scripts/format.sh` prints `Error processing ...: Use Microsoft.CodeAnalysis.CSharp.SyntaxFactory.Identifier or ... to create identifier tokens. (Parameter 'kind')` and does not format the file. The code of `da4470c0` formats it. The RH5404 fix on a class that holds such a line throws the same exception (`apply-fix.sh RH5404`: `fixed` in one iteration on `da4470c0`). Failing and holding members are listed below. | Refuse the class: pick only tokens of the kind `StringLiteralToken`, so an identifier stays as written, as on `da4470c0` and `main`. RH5602 does not report U+FEFF, so no diagnostic remains. FMT-CLEAN-011 and the summary then name the class. The lead checks this against the maintainer's decision 5, whose wording ("whitespace inside a directive token's own text") has no exception; its examples and its reason (RH5602 reports the line) are about string literals and `#:` lines only. |
| 6 | medium | `DirectiveLineEndWhitespaceTests.EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` | FC-003, FC-017 | – | PR-introduced | The test should hold every whitespace character at every place, but it always writes a plain space in front of the character under test. The character is therefore never directly behind a token, and the test stays green while finding 5 throws. | Also put each character directly behind the directive, with a row that ends in an identifier (`#pragma warning disable CS0169`, `#define FOO`), and one code-fix or node-level case with the same line. The expected text follows the decision on finding 5. |

**Members of finding 5.** Run through the CLI under LF and CRLF, each with `<FEFF>` alone and with `<FEFF>` and two spaces:

- Fail: `#define FOO`, `#undef FOO`, `#if DEBUG`, `#pragma warning disable`, `#pragma warning disable CS0169`, `#pragma foo bar`, `#pragma foo 'a`, and `#define FOO` and `#pragma foo bar` in a branch the build does not compile. With `<FEFF>` alone: `#pragma foo é`, `#pragma foo /* a`, `#pragma foo "a"u8`. In all of them the last token is an identifier.
- Hold: the same lines with a space in front of `<FEFF>`, and every one of them with U+001A, U+00A0, U+3000, U+2028, or U+0085 instead; a numeric last token, a closed string, a message, a `//` comment, and every string that is not closed, with `<FEFF>` too.
- Not reached by the CLI: `#else`, `#endif`, `#nullable enable`, `#line default`, and `#warning` with `<FEFF>` directly behind the word. The compiler reports a syntax error, and the file is skipped.

The class is not that of finding 2. That finding was about whitespace the formatter kept and RH5602 reported; here the formatter fails, and RH5602 reports nothing for the character.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which token is shortened (`SpanStart < contentEnd && Span.End > contentEnd`) | every token of the directive, skipped text included | `TrimEnd(SyntaxToken)`, which builds every kind but identifiers, character literals, and numbers | The filter lets an identifier through that the builder rejects | finding 5 |
| Which trivia is shortened | unchanged | `TrimEnd(SyntaxTrivia)`, which now trims the text itself instead of cutting it at `contentEnd` | The same result: the content ends in front of or inside the trivia | holds |
| What counts as whitespace | `SyntaxFacts.IsWhitespace` and `IsNewLine`, now in one helper | RH5602: `char.IsWhiteSpace` | The formatter's set holds the analyzer's, plus U+001A and U+FEFF | holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| End of a directive line's content | `CleanupPhase.TrimEnd(string)`, used for the line, the token, and the trivia | one owner |
| What RH5602 may report on a directive line | RH5602-001, SHARED-DIAG-003 | agree |
| Whitespace in a token's own text | FMT-CLEAN-011; FMT-CLEAN-004, FMT-TAB-002, FMT-TAB-003, and SHARED-FIX-003 refer to it | agree |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `WhitespaceAtTheEndOfADirectivesTokenText...`, `WhitespaceAtTheEndOfALiteralThatIsNotClosedIsRemoved`, the new rows of the active, inactive, and end-of-file tests | exact output for token text | any other character, a second pass that changes something, LF or CRLF alone | `AssertRuleResult` | adequate |
| `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` | every whitespace character at every place | the character directly behind a token | `AssertRuleResult` | too weak: finding 6 |
| `BlankLinesBehindTheLastDirective...` | FMT-CLEAN-007, decision 4 | a removed line between the directives, a kept one behind them | `AssertRuleResult` | adequate |
| `EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace` | only the cleanup phase removes it, token text included | another phase's output without it | `ObservedPipeline` | adequate |
| `CleanupPhaseDirectiveLineEndCostTests` (2) | linear cost | a ratio above 7 | `CleanupPhase.Execute` | adequate |
| RH5404 fix test | the fix's exact result | any other text | `VerifyCodeFixWithEndOfLine` | adequate |
| RH5602 formatter test | formatter output is free of the diagnostic, token text included | a diagnostic left | `VerifyFormatter` | adequate |

Every changed expected value is decided by maintainer decision 4 or 5 of the change doc.

### Runs

- `scripts/format.sh --force`, twice, over 1,116 fixtures: 47 forms of directive lines, up to 10 kinds of whitespace, active and inactive, LF and CRLF. 48 files throw (finding 5). In every other file the CLI does not skip, no whitespace is left at the end of a directive line, region lines apart, and the second pass changes nothing.
- The first 500 of them on a copy of `da4470c0`: no file throws.
- `scripts/apply-fix.sh RH5404` on the head and on the copy of `da4470c0`; `--diagnostics-only RH5602` on three members of finding 5.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd"`: 77 passed.

### Failure classes dismissed

- FC-001, FC-002, FC-015, FC-044 — see *Guard scope* and *Policy ownership*; nothing is predicted.
- FC-004, FC-005, FC-019 to FC-021, and the gap and removed-token matrices — no token, comment, or directive is moved or dropped.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045 — only the end of a literal that is not closed changes, which no program reads; closed literals keep their text.
- FC-007 to FC-009, FC-030 — no code fix changes; the exception in a fix is finding 5.
- FC-010 to FC-014 — the second pass is a no-op, the scan is one backward loop, and the formatter and RH5602 agree now.
- FC-027, FC-028 — active and inactive branches and the code-fix entry point were run.
- FC-032 to FC-035, FC-037 — the results of 13 and 14 are newer than the last C# change, the expected values come from the spec examples, and there is no text-only claim.
- FC-038 to FC-043 — no shape is declared unsupported. The remaining matrices do not apply.
- FC-046 — one walk per directive; the cost tests pass.

### Architecture findings

_None._

### Hints

- `#region X` with U+FEFF or U+001A at its end keeps that character, on `da4470c0` too. It damages nothing, and RH5602 does not report it.

### Follow-up candidates

_None._
