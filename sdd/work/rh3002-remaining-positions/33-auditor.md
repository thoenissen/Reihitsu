Role: auditor
Commit: f7b683a7548c821ef9b8ef2d0dcc2262e86d71c9
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named decisions 18 to 20, the escalation-9 answer, and batch 3, which I read in `00-lead.md`.

## Scope

- Head: f7b683a7548c821ef9b8ef2d0dcc2262e86d71c9. The checkout matched it, and the working tree was clean.
- Base: `origin/main` c20d397cb3fdd79185fb73ca0b17ef0b1540c224. `git ls-remote` confirms this SHA, and it is an ancestor of the head through the merge 7304ccbc.
- The merge resolved cleanly: `git show --remerge-diff 7304ccbc` is empty. What the merge brought in (RH3103, the formatter's header line starts, RH5102, RH7110, squad notes) is excluded from this audit.
- This audit covers the delta against 9223c4801e2671acd17a20782d0aef92e8fe0252 (audit 23). That delta carries out decision 18 (revised by decisions 19 and 20 and batch 3) and repair round 2 (change doc only). It is a repair delta, not a full audit; scope did not grow.
  - Production: `RH3002ReadingChangeUtilities` (both checks restated by cause, with position-based token navigation), and `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer` (both checks moved into the guard list of `IsUnnecessary`; the `catch` returns `true` again, as on `main`; three summaries rewritten).
  - Spec: RH3002-013 and RH3002-014. Change doc: the `with (` section, a new t1–t3 section, the RH3002-014 section, *Decisions* (including the batch-3 subsection), *A statement too deep to read again*, and *Alternatives*.
  - Tests: `…DelimitedPositionTests`, `…DeepStatementTests`, `…AnalysisCostTests`.
- The diff matches handovers 24 to 32. `scripts/lane-check.sh behavior-change`: confirmed.

Probes ran under `/tmp/aud33`. `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`, LF and CRLF. LF and CRLF gave identical results throughout. Each probe ran on the head Release build and, where named, on a temporary worktree of `main` c20d397, which I have since removed. I wrote fixtures that hold `with` from Python with `chr(92)` and checked the bytes with `grep` and `od`; my first attempt with a here-document wrote a plain `with` instead.

## Previous findings

- **#5: open, for one member only: B3, the Unicode-escaped spelling.**
  - Audit 23 prints B3 as `[(with(5))]`, and its prose says `ValueText == "with"` "also matches `@with` and `with`". The second spelling is `with`, decoded on the way into the handover. The row's data shows this: head at 2 terms (the re-parse) reported B3, which it cannot do for a plain `with`, because that removal gives CS9355.
  - B3 still fails. It is now kept at every depth, while the parser reads `[with(5)]` as an invocation. See #7.
  - Every other member is closed. A1–A5 (prefix operators and a range right operand in front of `into`), B1 and B2 (`@with`), and the outer pairs of C1 and C2 now give the same output at 2 and at 100 000 terms. The guards decide both positions at every depth, and the `catch` no longer holds a second statement of either condition.
  - `…DeepStatementTests` pins every one of these members with a `DataRow(2)` / `DataRow(100000)` pair. I also traced the walk for arms no test holds: a `switch` expression ending a query's `select`, a `group … by (q)` that ends with a pair, both branches of a conditional parenthesized, and `checked(…)`. The probe fixture is `/tmp/aud33/fix/F.cs`. All were decided as RH3002-014 states, and the fix run gave 2 fixed, 0 invalid-result, 0 parse-error.
- **#6: closed.**
  - RH3002-014 is stated by its cause, with the arms as examples. RH3002-013 reads past every leading pair; batch 3 decided t1–t3. The change-doc deep section is re-derived.
  - The new sentence on the `with` spelling states a false parser fact. It belongs to #7's class and is reported there.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | high | `RH3002ReadingChangeUtilities.StartsElementAsSpreadOrWithElement` (`ValueText == "with"` plus `Text.StartsWith("@") == false`, and the inline comment above it); `sdd/specs/analyzer/RH3002.md` RH3002-013 (normative sentence, `Why:`, example `i`); change doc `rh3002-remaining-positions.md`: the `with (` section's After text, *Decisions* "The parser takes `with` for the keyword by the identifier's value…", *Alternatives* "`with` by its written spelling"; tests `…DelimitedPositionTests.PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsNotReported` (line 511), the `i` line of `…ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported` (lines 327 and 350), `…DeepStatementTests.PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsNotReportedAtAnyDepth` (line 251) | FC-023, FC-044, FC-035 | #5 | PR-introduced | **What the code does.** The guard keeps every pair at the start of an element whose content starts with `with (`, because the spec says the parser reads the escaped spelling as the keyword. **What the parser does.** It reads the escaped spelling as an invocation. `scripts/compile-fixture.sh` on byte-checked fixtures (`/tmp/aud33/compile`): `int[] a = [with(5)];` **compiles**, while `int[] a = [with(5)];` gives CS9355. `string[] a = [with(5).ToString()];` compiles too, while the spec states that `[with(5).ToString()]` does not parse. The change doc's evidence ("CS9355 for `int[] b = [with(5)];`") does not reproduce. **Counterexample** (`/tmp/aud33/diag/esc/E.cs`, `static int with(int x)` in scope): `List<string> b = [(with(5)).ToString()];` and `List<int> d = [(with(5)) + 1];`. `main` reports both pairs under RH3002-002, at (10,27) and (11,24); head reports neither. With the pairs removed (`/tmp/aud33/compile/Removed.cs`), the code compiles as the same invocations. So head drops diagnostics that `main` gives, a visible change that rests on a false fact. *Visible output changes* does not list it, and line 310 of the change doc says the opposite. The element `[(with(5))]` and `int[] k = [(with(5))]` are kept as well. Under the batch 1 pattern (1A: report around any content; keep only a pair whose removal changes meaning), the element is reported under RH3002-001, because its removal changes nothing. **Members:** the escaped spelling as the element, as a receiver, and as a left operand at the start of an element, and as a pair around such a receiver or operand. All of them fail at every depth. **Members that hold:** a plain `with` (kept; CS9355 confirms the parser's reading); `@with` (reported, as the parser reads it); a generic `with<int>(5)`, which the parser reads as an invocation (`int[] a = [with<int>(5)];` compiles) and which the guard does not keep, because the next token is `<`. **Reachability:** whole-document analysis of any file with a method named `with` called through a Unicode escape. That is a rare input class, but the requirement's own cause gives the opposite answer for it. | The guard models the parser's classification of `with` (FC-044) and gets it wrong for the escaped spelling. This is the fourth audit in which RH3002-013's reading of the element's first token fails against the parser, so the lead decides it under *Architecture findings*. Refusing by the cause makes the check simpler, not larger. Keep the pair only when the token is the contextual keyword the parser reads: compare `Text == "with"` (exact written spelling, which also excludes `@with`), or read the token's `ContextualKind`, if the owner confirms that it matches the parser, in place of `ValueText` plus the `@` test. This is decision 18's original wording. Then correct RH3002-013 (escaped and `@` spellings are both not the keyword; `[(with(5))]` is reported under RH3002-001, its receiver and operand under RH3002-002), example `i`, the change-doc sentences and the *Alternatives* entry, the inline comment, and the three tests. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| 013: element start | `SyntaxTokenNavigationUtilities.GetPreviousToken(OpenParenToken)` is `[` or `,` with parent `CollectionExpressionSyntax` | RH3002-013 "first token of an element" | Exact. Same position as before, now position-based navigation | ok |
| 013: content's first token | `Expression.GetFirstToken()`, then past every `(` whose parent is a `ParenthesizedExpressionSyntax`. It does not read past a cast or tuple `(` | The parser's element-kind reading after Fix All; RH3002-013 "read past the `(` of every parenthesized expression" | Agrees for `..`. It over-keeps outer pairs whose inner pair stays (t1–t3, `[((..a) + b)]`), as batch 3 and decision 18 decided. The tuple boundary is pinned | ok |
| 013: `with` spelling | `ValueText == "with"`, not `@`-prefixed, next token `(` | The parser's contextual-keyword reading | Disagrees: the escaped spelling is not a keyword for the parser | #7 |
| 014: `into` position | `GetNextToken(CloseParenToken)` is `into` with parent `QueryContinuationSyntax` or `JoinIntoClauseSyntax` | RH3002-014 | Exact. Unchanged | ok |
| 014: right edge | From the content's last token, climb while `Span.End` equals the token's end and look for a `QueryExpressionSyntax`; then step back past the `)` of a parenthesized expression and repeat | The parser: a query ending at the right edge of what remains takes in `into`. RH3002-014 as clarified by decision 20 | Complete. Any query ending at the token is one of its ancestors, the climb cannot leave the content (the pair's own `)` follows), and RH3002 removes only parenthesized-expression pairs. The probes and the trace above hold | ok |
| Re-parse refused for stack depth | `catch (InsufficientExecutionStackException)` returns `true` | `main`'s catch; the guards | Same as `main`. 013 and 014 are now decided before the re-parse at every depth, so the catch no longer carries a copy of them | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Keep RH3002-013 and RH3002-014 pairs | `RH3002ReadingChangeUtilities` only, called from `IsUnnecessary`. `rg InsufficientExecutionStackException src`: the only catch now returns `true` | One owner. The second owner of audits 10, 17, and 23 is gone |
| `with` / `..` element reading, `into` capture | `rg '"with"\|WithKeyword\|IntoKeyword\|DotDotToken' src`: the analyzer hits are only `RH3002ReadingChangeUtilities` and the cast check's `WithKeyword` (a `with` expression, a different decision). Formatter hits are spacing and indentation | One owner |
| First token of a content once pairs are gone | `StartsElementAsSpreadOrWithElement` reads past every pair. `RH3002TypeArgumentListUtilities.GetRemainingToken` reads past only the pairs that `decisions` reports, for the cast reading | Two different decisions. The change doc's *Decisions* and *Alternatives* justify reading past every pair for 013 | ok |
| Token navigation | `Reihitsu.Core.SyntaxTokenNavigationUtilities`, reused | One owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…DeepStatementTests` new rows (escaped `with`, `@with`, pairs around a `with` receiver or operand, t1–t3 with `[((..a) + b)]`, tuple boundary, prefix and range arms, trailing pairs around a query, q9, q10, and q10 inside a pair), each `DataRow(2)` and `DataRow(100000)` | The same exact spans at both depths, as RH3002-013 and RH3002-014 state | A span missing or extra at either depth | `AssertReportedPairsAsync`: exact spans in document order, no other diagnostic | Adequate as assertions. The escaped-`with` row asserts an output whose premise is false (#7) |
| `…DelimitedPositionTests` changed or new `Verify` tests (spec examples `g`–`k`, q7–q10, r4; t1–t3; `[((..a) + b)]`; escaped, verbatim, and operand-around-`with` cells; prefix and range arms in `select`, `group`, `join`) | Exact markup, a compiled fix result, and re-analysis | Any extra or missing diagnostic, or a different fix result | `Verify` | Adequate. The escaped-`with` test and line `i` pin #7's wrong output |
| `…AnalysisCostTests.KeptPairInFrontOfIntoAroundAQueryInsideNestedKeptPairsIsAnalyzedInLinearTime` and `…ClosedByAnArgumentListInsideNestedKeptPairsIsReportedInLinearTime` | Linear growth of the right-edge walk over nested trailing pairs, on both the keep side and the report side | Superlinear time, or a wrong diagnostic count | `AssertAnalysisGrowsLinearlyAsync` | Adequate. They pair the kept shape with its reported twin (FC-003) |

## Failure classes dismissed
- **FC-001, FC-002:** each condition is an explicit token check on exactly the span the requirement names (see *Guard scope*). Its one gap is the spelling (#7).
- **FC-003:** every new condition is tested on both sides: `with` against `@with`, a parenthesized-expression `(` against a tuple `(`, a trailing parenthesized `)` against an argument-list `)`, the prefix and range arms against the same arms closed by `F(…)`, and q10 against q10 wrapped in a pair.
- **FC-004, FC-005, FC-019 to FC-022, FC-026, FC-030:** `CreateReplacement`, `IsFixable`, and the fix path are unchanged. The change only keeps more pairs. The probe's fix run gave 0 invalid-result and 0 parse-error.
- **FC-006, FC-007, FC-008:** no new pair is reported. Every changed output is a pair now kept, so Fix All removes fewer pairs. The fix results of the new `Verify` cells compile and re-analyse clean.
- **FC-009:** no new code action.
- **FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043:** no formatter, precheck, or layout change in the delta.
- **FC-015, FC-016:** see *Policy ownership*. One owner per decision; the sibling arms are covered by the walk.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-024, FC-025, FC-027:** no declaration kind is involved. The parent axis of both positions is fixed by the token checks, and nesting is covered by the read-past loops.
- **FC-031:** the class summary, both method summaries, the `IsUnnecessary` guard comment, the `IsWholeExpressionPosition` summary, and the `ParsesAsWrittenWithoutParentheses` summary and `<returns>` describe the new code. The `GetTokensWithoutParentheses` remark ("the parse check can still overrule such a decision") still holds for the other guards. One inline comment states the false parser fact (#7). No `TODO`, no tracker numbers.
- **FC-032:** every probe ran on a fresh build of head (`scripts/build.sh`, 0 warnings) and of `main`.
- **FC-033, FC-034:** not a bug reproduction.
- **FC-037:** not applicable.
- **FC-045:** no type is read.
- **FC-046:** both checks now run for every pair, but each starts with one position-based neighbour lookup.
  - The analyzer already makes that lookup for every pair (`IsFollowedByAssignmentOperator`, `OpensDeclarationPosition`), so it adds no new cost class.
  - `GetFirstToken` and the read-past loop run only at an element start. The right-edge walk runs only in front of `into`.
  - Each step of the walk climbs only the nodes ending at the current token, and one step back past a `)` descends one or two levels. Both stay linear in the trailing pairs.
  - The implementer moved to `SyntaxTokenNavigationUtilities` after the field-initializer cost tests caught Roslyn's quadratic sibling scan. The two `into` cost tests cover nested trailing pairs.

## Architecture findings

#7 repeats the class of #5 (and #1, #3).
- **Decision:** whether a pair at the start of a collection-expression element keeps the element from becoming a spread or a `with` element.
- **Components:** `RH3002ReadingChangeUtilities.StartsElementAsSpreadOrWithElement`, which states the parser's reading of the element's first token, and the parser, which the re-parse used to ask.
- **History:** audits 10, 17, and 23 found the decision failing between the re-parse and a stand-in. Decision 18 removed the stand-in, so 013 now has one owner and agrees across depths. This audit finds that owner modelling the parser's keyword classification and getting the escaped spelling wrong.
- **Input:** `[(with(5)).ToString()]` and `[(with(5)) + 1]` with a method `with` in scope (*Findings*).
- **Refusal by the cause:** decide by the token exactly as the parser classifies it, by its written text `with` or its contextual kind. This deletes the `@` special case rather than adding one.

## Hints
- Change-doc *Decisions* cites "CS9355 for `int[] b = [with(5)];`" as `scripts/compile-fixture.sh` evidence. The fixture I wrote through a here-document lost the escape and held a plain `with`; the byte-checked fixture compiles without CS9355. Any other `\u` evidence in the run's handovers is worth re-checking with `grep` or `od` on the written bytes (`squad/README.md`, *Rules for every role*).

## Follow-up candidates
_None._
