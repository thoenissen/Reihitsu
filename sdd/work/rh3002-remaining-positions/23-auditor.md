Role: auditor
Commit: 9223c4801e2671acd17a20782d0aef92e8fe0252
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It pointed me at decision 17 and the escalation-9 answer, which I read in `00-lead.md`.

## Scope

- Head: 9223c4801e2671acd17a20782d0aef92e8fe0252. The checkout matched it, and the working tree was clean.
- Base: `origin/main` 268afcfff042a68f619c226a8e05464e40d7a881. `git ls-remote` confirms this SHA, and it is an ancestor of the head.
- This audit covers the delta against 90f591d68afc001fccd9037c6b787749fa4472a3 (audit 17). That delta carries out decision 17, an architecture finding, not a repair round.
  - Production: the `catch` of `ParsesAsWrittenWithoutParentheses`, and the new `RH3002ReadingChangeUtilities` (accepted under escalation 9, answer A).
  - Spec: RH3002-013 and RH3002-014.
  - Change doc: the `with (` section, the `using` section, *A statement too deep to read again*, and *Alternatives*.
  - Tests: `…DeepStatementTests`.
- Scope did not grow. The diff matches handovers 18 to 22. `scripts/lane-check.sh behavior-change`: confirmed.

Probes ran under `/tmp/aud23`; that directory holds the fixtures and the generator `gen/gen.py`.
- `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`, run on the head build and on a temporary worktree of `main` 268afcf, which I removed afterwards. Every run covered LF and CRLF, and the two gave identical results.
- The fixture is one statement, `var s = <members> + a + a + …`, with the chain at 2 terms (`shallow/S.cs`) and at 100 000 terms (`deep/D.cs`).
- `compile/K.cs` holds every member as written; `scripts/compile-fixture.sh` compiles it. `removed/R.cs` holds the members with the reported pairs removed (results below).

| Member | main, 2 | main, 100 000 | head, 2 | head, 100 000 |
|---|---|---|---|---|
| A1 `select (-from q in ys select q) into g` (user-defined unary `-` on the query result) | kept | kept | kept | **reported** |
| A2 `select (!from q in ys select q) into g` (user-defined `!`) | kept | kept | kept | **reported** |
| A3 `group p by (-from q in ys select q) into g` | kept | kept | kept | **reported** |
| A4 `join q in ws on p equals (-from r in ys select r) into g` | kept | kept | kept | **reported** |
| A5 `select (a..from q in ys select q) into g` (implicit conversion to `Index`) | kept | kept | kept | **reported** |
| B1 `[(@with(5))]` | kept | kept | reported | **kept** |
| B2 `[(@with(5)).ToString()]` | reported | reported | reported | **kept** |
| B3 `[(with(5))]` | kept | kept | reported | **kept** |
| C1 outer pair of `[((with(5)).ToString())]` | kept | kept | kept | **reported** |
| C1 inner `(with(5))` | reported | reported | reported | reported |
| C2 outer pair of `[((with(5)) + 1)]` | kept | kept | kept | **reported** |
| C2 inner `(with(5))` | reported | reported | reported | reported |

What happens once the pairs the deep run reports are removed (`removed/R.cs`):
- **A1** compiles with another meaning: the inner query takes in `into g select g`.
- **A3** fails with CS1061 (`g.Key` on `int`).
- **C1 and C2** become `[with(5).ToString()]` and `[with(5) + 1]`, which do not parse (CS1003).

## Previous findings

- **#3: closed.** Every member it listed is now reported at 100 000 terms:
  - `[(a).ToString()]`, `[(a) + b]`;
  - `a + (p) into`, `-(p) into`, the outer pair of `a * ((p)) into`, `equals b + (q) into`;
  - `a..(p) into`.

  `…DeepStatementTests` pins each of them with a `DataRow(2)` and a `DataRow(100000)` cell, and those cells passed in handovers 20 and 21. B2 is a member that #3's enumeration did not name; it is reported as #5.
- **#4: closed.**
  - The "whatever its content" paragraphs are gone, so RH3002-002 no longer contradicts RH3002-014.
  - Change-doc line 503 is narrowed to the pair whose `(` is the first token of the resource.
  - The old line 507 is replaced. The replacement text is wrong for the #5 members; that is reported in #6.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | high | `RH3002ReadingChangeUtilities.StartsElementAsSpreadOrWithElement` and `KeepsQueryFromTakingInInto`, read from the `catch (InsufficientExecutionStackException)` of `ParsesAsWrittenWithoutParentheses` | FC-044, FC-001, FC-023, FC-016 | #1, #3 | PR-introduced | The fallback reads the two conditions differently from the re-parse it stands in for, so a statement too deep to read again gives other output than the same statement at ordinary depth (table under *Scope*). **(A) Right edge, 014.** The walk follows only four arms (binary right operand, `WhenFalse`, assignment right side, lambda expression body). A query at the end of any other construct also takes in the `into`. Members: prefix `-`, `+`, `!`, `~`, `^` and a range's right operand, in front of the `into` of `select`, `group … by`, and `join … equals`. Deep, these are reported; at ordinary depth, and on `main`, they are kept. Counterexample: `from p in xs select (-from q in ys select q) into g select g` (compiles). Without the pair, it compiles with the continuation inside the inner query; the `group` form fails with CS1061. **(B) Spelling, 013.** `firstToken.ValueText == "with"` also matches `@with` and `with`. The parser reads neither as a `with` element: the re-parse reports both at ordinary depth. Deep, they are kept, and the receiver member B2 `[(@with(5)).ToString()]` is one that `main` reports at every depth. **(C) Reported inner pairs, 013.** The first token is read only through pairs that wrap the whole content, not through the `(` of an inner pair the same run reports. In `[((with(5)).ToString())]` and `[((with(5)) + 1)]`, the deep run reports both pairs, and removing both gives code that does not parse. At ordinary depth the re-parse removes the reported inner pair along with the outer one and keeps the outer pair, as `main` does. **Members that hold:** every cell of `…DeepStatementTests`. A cast arm does not occur, because `(object)from …` does not parse as a cast. The lambda arm alone is kept by RH3002-003. `await` (CS1995) and a throw expression are not allowed there. By trace, `[((..a) + b)]` is reported at both depths, because RH3002-002 never reports an inner pair around a range. No 014 analogue of (C) exists: an inner pair at the right edge ends in `)`, or is kept by RH3002-002 or RH3002-003. **Reachability:** every member compiles (`compile/K.cs`) and is reached by the analyzer on a whole document. A needs user-defined unary operators or an `Index` conversion on a query result. B needs a verbatim or escaped `with`. C needs a method named `with` plus a redundant pair. All of them also need a statement of about 100 000 terms. This is a rare input class, but every member puts a diagnostic where the requirement's own cause gives the opposite answer. | The fallback models the parser's reading and misses cells (FC-044). This is the third audit in which this decision fails between the same two components, so the lead decides it under *Architecture findings* (refuse the class first). One refusal by the cause, as cheap token checks: **014:** keep the pair when the content's last token is the last token of a query expression inside the content, whatever construct holds it. That is an upward walk from the last token, bounded by the content. **013:** compare the token's `Text`, not its `ValueText`, with `with`. Read the first token past the `(` of every leading inner pair that is in `reportedExpressions` and fixable, which matches RH3002-002's "after the pairs inside it that are reported themselves". A coarser alternative is past every leading `(`; it keeps only whole-element pairs, which `main` does not report either. Add the A, B, and C cells at 2 and 100 000 terms. `RH3002TypeArgumentListUtilities.GetTrailingOperand` already follows the right-edge arms that (A) misses; see *Policy ownership*. |
| 6 | medium | `sdd/specs/analyzer/RH3002.md` RH3002-014, first paragraph; RH3002-013, first paragraph. Change doc `rh3002-remaining-positions.md`, *A statement too deep to read again* and the added `with (` paragraph | FC-016 (the spec lists cells, not the cause) | – | same requirement | **RH3002-014:** the MUST lists the four arms and then says "any other content … MUST be reported under RH3002-001 … at any depth". So it demands that A1 to A5 be reported at ordinary depth too, where the code keeps them through the re-parse and where removing the pair changes meaning. Its own `Why:` states the general cause: "Each construct whose last token is the last token of an expression it holds lets that expression run on to the right". **RH3002-013:** "its content, through the pairs inside it" can be read as wrapping pairs only, which reports the C outer pairs at every depth, or as through reported inner pairs, which keeps them, as the ordinary-depth code does. Only the second gives a Fix All result that parses, so decision 1's pattern gives exactly one output and nothing visible is undecided. The text should state it. "The identifier `with`" does not say whether a verbatim or escaped spelling counts (B). **Change doc:** the deep section says a pair the two requirements keep "stays at every depth", and that the output equals `main` except for the `with (` receivers. That is false for A (reported deep, kept on `main`), B2 (kept deep, reported on `main`), and the C outer pairs (reported deep, kept on `main`). | Follows #5. State RH3002-014's condition by its cause, "a query ends at the last token of the content, inside any construct", with the four arms as examples. State RH3002-013's first token as read past the pairs inside the content that are reported themselves, and spelled `with`. Re-derive the change-doc deep section from the repaired code. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Fallback 013: element start | `OpenParenToken.GetPreviousToken()` is `[` or `,` with parent `CollectionExpressionSyntax` | The re-parse's element; RH3002-013 "first token of an element" | Exact. Unchanged from audit 17 | ok |
| Fallback 013: content's first token | `GetUnparenthesizedExpression(content).GetFirstToken()`, which skips wrapping pairs only; `ValueText == "with"`, then next token `(`, or `..` | The parser's element-kind reading after the Fix All removals, read by the re-parse at ordinary depth | Disagree: spelling (B), and the `(` of a reported inner pair (C) | #5 |
| Fallback 014: `into` position | `CloseParenToken.GetNextToken()` is `into` with parent `QueryContinuationSyntax` or `JoinIntoClauseSyntax` | RH3002-014 | Exact. Unchanged from audit 17 | ok |
| Fallback 014: right edge | An iterative walk over binary `Right`, `WhenFalse`, assignment `Right`, and lambda `ExpressionBody`, after wrapping pairs | The parser: a query whose last token is the content's last token takes in `into`; the re-parse at ordinary depth; RH3002-014 `Why:` | Narrower: prefix unary and range right operand are missing (A) | #5, #6 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Keep RH3002-013/014 pairs | The re-parse in `ParsesAsWrittenWithoutParentheses` when it runs, and `RH3002ReadingChangeUtilities` when it is refused. `rg InsufficientExecutionStackException src`: the only analyzer catch | Two statements of one decision by design (decision 17). They disagree on the #5 members |
| Right edge of an expression | `RH3002TypeArgumentListUtilities.GetTrailingOperand` (adds prefix unary, cast, `await`, `throw`, `ref`, range), `IsSafeAssignmentTarget`, and the new walk in `KeepsQueryFromTakingInInto` | Handover 20 deliberately kept the new walk to the spec's four arms. The arms it left out are exactly the failing members of (A). Part of #5/#6 |
| Unwrapping pairs | `GetUnparenthesizedExpression`, reused (`internal static`) | One owner |
| `with (` / `..` element reading | Only `StartsElementAsSpreadOrWithElement` (`rg "\"with\"\|DotDotToken" src/Reihitsu.Analyzer src/Reihitsu.Core`) | One owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Every test of `…DeepStatementTests`, each with `DataRow(2)` and `DataRow(100000)` | The same reported spans at ordinary depth and when the re-parse is refused | A span missing or extra at either depth | `AssertReportedPairsAsync`: exact spans in document order, no other diagnostic, 60 s bound | Adequate for its cells. Pairing every deep cell with its shallow twin is the right shape (FC-003) |
| Element side (`…WithInvocationAsAnElement…`, `…AsTheReceiver…`, `…AsTheOperand…`, `…DirectlyInsideAPair…`, `…NeitherARangeNorAWithInvocation`, `…DoesNotStartAnElement…`) | RH3002-013's condition holds at both depths | Same | Same | No cell for a verbatim or escaped `with` (B), or for an outer pair around a reported inner pair (C). Missing cells of #5 |
| Into side (`…AroundAQuery…`, `…AlongTheRightEdge…`, `…NoQueryEndsAtTheLastToken…`, `…PrimaryContentAsAnOperand…`, `…NonPrimaryContent…`, `…NoIntoFollows…`) | RH3002-014's condition holds at both depths | Same | Same | One cell per listed arm. No cell for a prefix unary or range arm (A). Missing cells of #5 |
| `ChainLength = 100000` | The refusal is reached | The deep rows pass without the refusal | — | Unchanged since audit 17, which checked it under `DOTNET_TieredCompilation=0` and an 8 MB stack. My probe confirms it: the deep output differs from the shallow output |

## Failure classes dismissed
- **FC-002:** both conditions are explicit token and node checks. Their gaps are in scope (#5), not a missing qualifier.
- **FC-003:** every test pairs both depths, and the two sides of each condition are covered for the cells the tests hold.
- **FC-004, FC-005, FC-019 to FC-021, FC-022, FC-026, FC-030:** the fix path (`CreateReplacement`, `IsFixable`, Fix All) is unchanged. The repair only changes which pairs the analyzer reports when the re-parse is refused.
- **FC-006, FC-007, FC-008:** the fix code is unchanged. The meaning-changing and unparsable removals at depth are in #5. Decision 14 records that the fix run aborts at that depth anyway.
- **FC-009:** no new code action.
- **FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043:** no formatter, precheck, or layout change.
- **FC-015:** see *Policy ownership*; folded into #5.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-024, FC-025, FC-027:** no declaration kind is involved. The parent axis of both positions is unchanged since audit 17.
- **FC-031:** the summary and `<returns>` of `ParsesAsWrittenWithoutParentheses` describe the new catch. The new type's summaries describe its two methods. The deep test summaries are rewritten for both depths. No `TODO`, no tracker numbers. The new file ends without a newline, like its three RH3002 siblings.
- **FC-032:** every probe ran on fresh builds of head and `main`.
- **FC-033 to FC-035:** not a bug reproduction. The expected values come from the spec (handover 19).
- **FC-037:** not applicable.
- **FC-045:** no type is read.
- **FC-046:** both walks are iterative, descend from the pair only, and run only for a pair whose re-parse was refused. `GetFirstToken` and `GetNextToken`/`GetPreviousToken` are non-recursive Roslyn navigation. The deep rows finish well inside the 60 s bound (the head deep probe took 7.6 s in total). The list-length cost is the existing follow-up.

## Architecture findings

#5 repeats the class of #1 and #3.
- **Decision:** whether a pair at the start of a collection-expression element, or in front of `into`, is kept when the re-parse cannot run.
- **Components:** the re-parse in `ParsesAsWrittenWithoutParentheses`, and the syntactic fallback that stands in for it (`RH3002ReadingChangeUtilities`). The two requirements state that decision (RH3002-013 and RH3002-014), and the spec text lists cells rather than the cause (#6).
- **History:** the decision has now failed in three successive audits, each time with members the previous enumeration did not name:
  - Audit 10: the fallback reported every pair.
  - Audit 17: the fallback kept every pair in the two positions.
  - This audit: the fallback misses a spelling, reported inner pairs, and right-edge arms.
- **Input:** the table under *Scope*.

## Hints
- RH3002-014's `Why:` already holds the general cause. Its MUST lists four arms, and the same four were copied into the fallback. A right-edge walk with more arms (`GetTrailingOperand`) already exists in the rule's own utilities.

## Follow-up candidates
_None._
