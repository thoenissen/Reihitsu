Role: auditor
Commit: 1b229b54a6abc7056e3b096ce854ffd212c47a6b
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named decision 21 and the handovers from 33 on, which I read in `00-lead.md` and in `33-auditor.md` to `38-spec-checker.md`.

Escapes: every `\u0077ith` in this handover is the six-character Unicode escape of `w`, backslash included, followed by `ith`. I wrote this handover and every probe fixture from Python with `chr(92)`, and checked the bytes with `grep` and `od -c`.

## Scope

- Head: 1b229b54a6abc7056e3b096ce854ffd212c47a6b. The checkout matched it, and the working tree was clean.
- Base: `origin/main` dbf08c71f75c8418acc686c137f6ae847965a19b. `git ls-remote` confirms this SHA, and it is an ancestor of the head through the merge d88f294e.
- The merge resolved cleanly: `git show --remerge-diff d88f294e` is empty. What it brought in (RH3202 and the chained-member code fixes, `OrderingDeclarationUtilities`, the RH2004, RH8xxx, RH4106, RH4111, RH5xxx tests, and an additive helper `ApplyCodeFixesAtInOrderAsync` in the code-fix test base that no RH3002 test calls) is excluded from this audit.
- This audit covers the delta against f7b683a7548c821ef9b8ef2d0dcc2262e86d71c9 (audit 33), which is `git diff f7b683a c32732c9`. That delta carries out decision 21. It is an architecture-finding change, not a repair round; scope did not grow.
  - Production: `RH3002ReadingChangeUtilities.StartsElementAsSpreadOrWithElement`, which now checks `Text == "with"` in place of `ValueText == "with"` plus the `@` test. Its summary and inline comment were rewritten, and the unused `using System;` was removed.
  - Spec: RH3002-013 (normative sentence, `Why:`, example lines `i` and the new `l`).
  - Change doc: the `with (` section, the *Decisions* `with (` paragraph, *A statement too deep to read again*, and *Alternatives*.
  - Tests: `…DelimitedPositionTests` (the spec example; the escaped-`with` test renamed to `…IsReportedAndFixed` and extended with `e`, `f`, `g`) and `…DeepStatementTests` (the escaped-`with` row renamed to `…IsReportedAtAnyDepth` and extended).
- The diff matches handovers 34 to 38. `scripts/lane-check.sh behavior-change`: confirmed.

Probes ran under `/tmp/aud39` on the head build (`apply-fix.sh` runs through `dotnet run`, which builds the head first). `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`, LF and CRLF, which gave identical results.

## Previous findings

- **#7: closed.** The guard now decides the `with` element by the identifier's written text. I checked every member of #7 and further spellings it did not name. Each was checked on byte-checked fixtures with `static int with(int x)` in scope.
  - **Compiler** (`/tmp/aud39/compile`, `scripts/compile-fixture.sh`): the element `[X(5)]`, the receiver `[X(5).ToString()]`, and the operand `[X(5) + 1]` all compile for each of these spellings X: `\u0077ith`, `\U00000077ith`, `w\u0069th`, `wit\u0068`, and `@with`. So the parser reads every one of them as an invocation. For the plain `with`, the element gives CS9355 and the receiver and operand give CS1003, so the parser reads only the exact spelling as the `with` element.
  - **Analyzer on head** (`/tmp/aud39/diag`, one file per spelling). The lines are the element `a`, the receiver `b`, the operand `d`, a pair around a receiver `e`, a nested pair `g`, and the element in second position `h`.
    - For all five non-exact spellings, all 8 pairs are reported.
    - For the plain `with`, only the inner pairs of `e` and `g` are reported. The pairs of `a`, `b`, `d`, and `h` and the outer pairs of `e` and `g` are kept.
    - This matches RH3002-013 as it now reads, and it matches the compiler.
  - **Fix** (`scripts/apply-fix.sh RH3002`, same directory): 12 fixed, 0 not-converged, 0 parse-error, 0 invalid-result.
  - **Depth:** at 100 000 terms the guard returns `false` for the escaped spelling, and the `catch` returns `true`. So depth and ordinary depth agree. `…DeepStatementTests` pins this for the element, receiver, operand, and both pairs around a receiver or operand.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| 013: `with` spelling | `firstToken.Text == "with"` (the token's written text, without trivia), `IdentifierToken`, next token `(` | The parser's contextual reading of the `with` element at the element's first token | Exact. Every non-exact spelling (`@with`, `\u0077ith`, `\U00000077ith`, `w\u0069th`, `wit\u0068`) compiles as an invocation and is reported. The exact spelling is the keyword (CS9355 or CS1003) and is kept. Both sides are probed and tested (FC-003) | ok |
| 013: element start and read-past loop | Unchanged since audit 33 | RH3002-013 | Unchanged | ok |
| Re-parse refused for stack depth | `catch (InsufficientExecutionStackException)` returns `true`, unchanged | The guards | The escaped spelling is no longer kept by the guard, so at depth it is reported, as the re-parse reports it at ordinary depth | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether an identifier starts a `with` element | `rg '"with"\|WithKeyword\|ValueText ==\|StartsWith\("@"' src/Reihitsu.Analyzer src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core`. The only code owner is `RH3002ReadingChangeUtilities.cs:45`. `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs:217` `case SyntaxKind.WithKeyword` is the `with` expression, a different decision, and was not changed. The other `ValueText ==` hits compare names in other rules | One owner |
| Keyword reading by token text in RH3002 | `rg 'ValueText\|\.Text ==\|ContextualKind\|IsContextualKeyword'` over the RH3002 analyzer and code-fix files finds line 45 and the declaration scan's `SyntaxFacts.IsContextualKeyword` (analyzer line 404). That scan is on `main` and outside the run's diff, and it reads token kinds, not spellings | No second copy of the `with` decision |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| D `ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported` (lines `i` and `l` changed or added) | The spec example: escaped-`with` element and receiver reported and fixed to `[\u0077ith(5)]` and `[\u0077ith(5).ToString()]`; plain `with` kept; `@with` reported | A missing or extra diagnostic, or a different fix result | `Verify` (exact markup, compiled fix result, re-analysis) | Adequate. The plain and `@` lines in the same fixture pin both sides of the boundary |
| D `PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsReportedAndFixed` | Every pair whose content starts with the escaped spelling at an element start is decided as on `main`: element, receiver, operand, both pairs around a receiver or operand, and both pairs of a nested pair (9 pairs) | A pair kept, or a fix result other than the stated text | `Verify` | Adequate. It mirrors the existing `@with` test |
| S `PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsReportedAtAnyDepth`, `DataRow(2)` and `DataRow(100000)` | The same 7 exact spans, in document order, at both depths | A span missing or extra at either depth | `AssertReportedPairsAsync` (exact spans, no other diagnostic) | Adequate. The C# regular strings hold `\\u0077`, so the source carries the escape |

The test implementer did not test the other escapes (`\U00000077ith` and partial escapes). I probed them and they hold (above). They reach the same single string comparison as the tested escape, so I make no finding of this.

## Failure classes dismissed
- **FC-001, FC-002, FC-003:** the one changed condition compares the token's text with exactly the spelling the parser reads. Both sides are tested, and the other sides are probed (*Guard scope*).
- **FC-004, FC-005, FC-019 to FC-022, FC-026, FC-030:** `CreateReplacement`, `IsFixable`, and the fix path are unchanged. The change hands escaped-spelling pairs back to the existing RH3002-001 and RH3002-002 decisions, as on `main` for the receiver and operand. The probe's fix run gave 0 parse-error and 0 invalid-result, and every fix keeps the escape in the identifier's text.
- **FC-006, FC-007, FC-008:** the newly reported escaped-element pair is removed to an invocation that compiles (compile probe), and Fix All converges. The test fixtures re-analyse clean.
- **FC-009:** no new code action.
- **FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043:** no formatter, precheck, or layout change.
- **FC-015, FC-016:** see *Policy ownership*. The sibling spellings are covered by the same comparison and were probed.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-023:** this is the class of the change: Unicode-escaped and verbatim identifiers. Five non-exact spellings and the exact one were probed against the compiler and the analyzer.
- **FC-024, FC-025, FC-027:** no declaration kind is involved. The position is fixed by the unchanged element-start check.
- **FC-031:** the method summary ("written exactly so") and the inline comment describe the new comparison. The class summary and the `ParsesAsWrittenWithoutParentheses` summary still hold. The changed test summaries describe their new assertions. No `TODO`, no tracker numbers.
- **FC-032:** the probes ran on a head build made by `apply-fix.sh`. The merge of `main` changed only an additive test-base helper that RH3002 tests do not call, so the implementer's 576 RH3002 results are unaffected; the validator runs the default set.
- **FC-033, FC-034:** not a bug reproduction.
- **FC-035:** the expected values follow the spec text and the compiler's reading, which I reproduced independently on byte-checked fixtures.
- **FC-037:** not applicable; the change is compiled behavior.
- **FC-044:** the class of #7. The guard now compares the written text, which is exactly the parser's distinction (no spelling other than `with` starts the element), so it no longer models a value-based classification.
- **FC-045:** no type is read.
- **FC-046:** one string comparison replaces two string checks. No new walk.

Check 10 (visible output): the escaped element `[(\u0077ith(5))]` is a new reported position, decided by the batch-1 pattern (1A: report around any content; keep only a pair whose removal changes meaning) and decision 21. The escaped receiver and operand return to `main`'s output. No rule page changed.

## Architecture findings
_None._ Decision 21 refused #7's class by its cause, the token's spelling as the parser reads it. That deleted the `@` special case and added nothing.

## Hints
_None._

## Follow-up candidates
_None._
