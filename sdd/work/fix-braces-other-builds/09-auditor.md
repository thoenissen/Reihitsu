Role: auditor
Commit: 937b5506d72014c83f7c4d8c32c30210accab46a
Verdict: pass

## Scope

Full audit of `1facd33a2ddd5298cdaa7c1537e257aa1a300f49...937b5506d72014c83f7c4d8c32c30210accab46a`. The checkout is the head SHA, `git ls-remote` gives the base SHA for `main`, the base is merged, and only `sdd/work/` changed since the green Release build on 0a6eb06. `scripts/lane-check.sh behavior-change`: confirmed.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings

_N/A — no confirmed finding._

Check 1, requirement by requirement:

- SHARED-BRACE-004, header, inside, directly behind: `CouldBracesChangeAnotherBuild`, called from `TryCreateChanges`, which both the registration and the application use, so single fix and Fix All decide alike.
- SHARED-BRACE-003: its order of checks and its cases are untouched. A `#pragma` pair wholly inside the body still passes to `SplitsDirectivePair`.
- FMT-STRUCT-003: the formatter's conditions are the same expressions as before the move (span, zero-width next token, root fact, end of the body).
- Issue goals: no fix alone or with Fix All, for `if` and `try`, all three rules, with tests. The case stands in SHARED-BRACE-004 instead of SHARED-BRACE-003 (decision 3), and the scope is wider than the issue's (decision 2).

Run for this audit, with fixtures outside the repository, deleted: `scripts/apply-fix.sh` for RH5405, RH5406, and RH5407 on seven shapes, LF and CRLF, chosen where no test was found for the shape.

| Shape | Result | As required |
|---|---|---|
| `else` with a one-line `try … finally`, `#if` behind it | RH5405 and RH5407: no fix | yes |
| Outer body ends in an `if`, `#if` with an `else` behind it, inside a `case` section | RH5406: no fix | yes |
| The same, in front of the closing brace of a lambda block | RH5406: no fix | yes |
| `#if X` holding two `else` branches, the second for the outer `if` | RH5406: no fix | yes |
| Own group's `#else` with a nested `#if Y`, then code, then `#if Z` | RH5406 and RH5405: fixed, one iteration | yes |
| `#if` group between an `else` and the `if` behind it | RH5406: fixed, one iteration | yes: the group stands in front of the owner's first token |
| `;` that ends the body only in the other build | `parse-error`, nothing run | the active build does not parse |

No test was re-run: no suspicion turned on one.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Conditional directive in the header or inside the body | end of the owner's first token to the end of the body's last token | `ControlFlowBraceTransform.CanWrap` | the same method and span | ok |
| Directive between header and body | trailing trivia of the header's end, leading trivia of the body's first token (`gapTrivia`, SHARED-BRACE-003) | `CanWrap`, leading trivia of the statement | both refuse; a directive always leads a token | ok |
| `#if` directly behind the body | leading trivia of the next token, zero-width tokens included, active `#if` only | the formatter, same method | same. The fix passes `false` for the root fact; a document's root always has the end-of-file token behind the body | ok |
| Body ends in a statement code can continue | ancestors of the last token up to the body | same method | same | ok |
| `;` of a `while` as the footer of a `do` | formatter only (`CanBeFooterOfDo`) | none | concerns no `if` or `else` body | ok |
| Directive pair split by the braces | whole document (`SplitsDirectivePair`) | RH7004, expression-body fixes | unchanged. Its conditional branch is still needed by those two callers | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which body next to a conditional directive gets no braces | `SyntaxTriviaUtilities.CouldBracesChangeAnotherBuild`; callers `ControlFlowBraceTransform.CanWrap`, `StatementBracesCodeFixProviderBase.TryCreateChanges` | one owner |
| Which body ends in a continuable statement | `SyntaxTriviaUtilities.EndsInContinuableStatement` | one owner |
| `#if` in front of a token | `SyntaxTriviaUtilities.StartsConditionalGroup`; callers the owner above and `ReihitsuFormatter` (two places). No copy left in `ReihitsuFormatterHelpers` | one owner |
| The written conditions | FMT-STRUCT-003; SHARED-BRACE-004 names it as the one statement and says what the conditions mean for `if` and `else` | consistent |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `NoFixIsOffered…` (RH5405, RH5406, RH5407) | the marked spans are reported, no action for any of them | an action is registered, or a diagnostic is missing | `VerifyNoCodeFixIsOffered`: checks the reports exactly and every diagnostic's registration | adequate |
| `FixIsOffered…`, one body | exact result | any character, line breaks included | `VerifyCodeFixWithEndOfLine` | adequate |
| `FixIsOffered…`, several bodies | exact result after one fix per diagnostic | same | `VerifyEachCodeFixWithEndOfLine` | adequate |
| `FixIsOfferedOnlyFor…`, `FixIsOfferedForTheElseBehindAHeader…`, `FixAllBraces…` | partial result, the rest still reported | braces around the withheld body, or a missing remaining report | `VerifyRemainingDiagnostics`: iterative and Fix All state | adequate |
| `FixIsOfferedForATopLevelLoop…` | exact result at the end of the file | same | `Verify` with a console output kind | adequate |
| `SyntaxTriviaUtilitiesTests.StartsConditionalGroup…`, `CouldBracesChangeAnotherBuild…` | each condition on both sides, root fact on both sides | the other Boolean | direct call | adequate; one short input per condition, the shapes are in the fix tests |
| Reversed tests in `RH5406…AnalyzerTests` | withheld for a group wholly inside the body | an action is registered | `VerifyNoCodeFixIsOffered` | adequate |
| Removed `NoFixIsOfferedForAnotherLineBreakInsideDisabledTextOfTheBody` | SHARED-FIX-008 | — | pinned on both sides by the two RH7107 tests the lead names, checked in the source | no gap |

Check 10: every changed expected value withholds a fix for a rare class. The recorded maintainer answers *A body stays unbraced where a directive can break its braces* and *What cannot be formatted safely is not formatted* (`sdd/changes/2026-12/brace-embedded-statements.md`) give that output for `if` and `else`, a group around an argument included. No rule page changes.

## Failure classes dismissed

Traced and held: FC-001, FC-002, FC-003, FC-005, FC-015, FC-016, FC-020, FC-026, FC-027, FC-044 (*Guard scope*, *Policy ownership*; the check reads no group's contents); FC-007, FC-008, FC-009 (registration and application share one check; Fix All tests); FC-017, FC-033, FC-034 (*Assertion adequacy*; the issue's own input is a test); FC-031 (every changed summary and comment read against the code); FC-046 (one walk of owner and body per diagnostic, below the existing walk of the whole root; no recursion).

- FC-004, FC-006, FC-018, FC-019, FC-021 to FC-025, FC-029, FC-030, FC-036, FC-045 — the change withholds a fix and writes no new text, name, or type.
- FC-010 to FC-014, FC-028 — the formatter's decision is moved unchanged, and the root fact is still supplied by the same two entry points.
- FC-038, FC-039, FC-041 to FC-043 — no shape is declared, and the precheck is untouched.
- FC-032 — the cleaner's Release build and focused runs are later than the last compiled change.
- FC-035 — the expected texts are the spec's examples or withheld fixes; the red run came before the code.
- FC-037 — no text-only claim is made.

Matrix cells: *Trivia in a gap* behind the body is covered by `NoFixIsOfferedWhereTriviaStandsInFrontOfTheIfDirective`; *Parents of the handled node* by the `if`, `else`, and `else if` tests; *Cost* as FC-046.

Checks 11 and 12: no special case beyond the refusal itself; the shared structure is the one decision 5 names.

## Architecture findings

_None._ The one of `01-spec-author.md` is closed by the shared owner.

## Hints

- The three new test classes each hold the same private helper `VerifyRemainingDiagnostics`. Other test classes write the same two `MarkupHandling` lines inline (RH4005, RH4103, RH4109). It is test scaffolding without a behavior, so it is a cleanup, not a finding; a shared place would be `AnalyzerTestsBase<TAnalyzer, TCodeFix>`.

## Follow-up candidates

_None._
