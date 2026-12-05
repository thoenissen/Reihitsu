Role: auditor
Commit: ab531045139d19e711dfce59288ef2ee54e18db1
Verdict: #1927: pass; #1905: pass; #1875: pass; #1876: pass

This is repair round 2. My prompt named the run, the head, the base, the previous audit, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (maintainer answers 1–7, decisions 16–20), `16-auditor.md`, the handovers `17` to `23`, the specs, the change doc `sdd/changes/2026-12/unowned-gap-joins.md`, and the diff fcb5679..ab53104.

**Scope grew.** The repair changed the spec: it added FMT-SPACE-030, a new spacing rule type `QueryKeywordSpacingRule`, and a new public member `JoinedGapUtilities.IsQueryKeywordGap`. So I audited the new requirement and its rule fully, with all twelve checks. That covers its counterparts too: the line-break join (FMT-BREAK-048), the precheck refusal (FMT-UNSUP-017), the earlier spacing rules in FMT-SPACE-002's order, the indentation phase, and the code-fix path. The rest of the production diff is byte-identical to what audit 1 checked: `git diff fcb5679..HEAD -- src` touches only `JoinedGapUtilities.cs`, `QueryKeywordSpacingRule.cs`, and `SpacingPolicy.cs`. So I reused audit 1's evidence for everything else.

## thoenissen/Reihitsu#1927

### Scope
Head ab53104, base `origin/main` c9a7d5d. I audited the repair delta against fcb5679, and audited FMT-SPACE-030 in full because scope grew (above).

### Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Answers 16A and 17B decide the output, and FMT-SPACE-030 specifies it. I copied audit 1's inputs (`/tmp/aud/q/q1.cs`, the cells of `/tmp/aud/r/r1.cs`) to `/tmp/aud2/q` and formatted them at ab53104. Every failing member audit 1 listed now gets one space: `select (x, x)`, `where (x > 0)`, `where !bb`, `select -x`, `select "a"`, `on F(x) equals F(y)`, `on (x) equals (y)`, `} equals new`, `orderby F(x) descending`, `group F(x) by x`, `equals F(y) into g`, and `from (int, int) t`. The members audit 1 named as holding still hold: a word neighbour, `in`, `let`, and the continuation `into` behind; the gaps between clauses with a line break keep it (`by x⏎into g`, `select x⏎into z`). |
| 2 | closed | FMT-BREAK-015 lists "postfix" among the operator wraps again. It also adds a sentence on the gap behind a postfix `++`, `--`, or `!`, with `xs[i++⏎..j]` kept and `xs[i⏎..j]` joined. That matches `ListElementInteriorJoinRewriter.IsOperatorWrap`, which did not change. `/tmp/aud2/q/p1.cs` keeps `xs[i++⏎..j]`, as on `main`. `RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` pins the `++`, `--`, and `!` rows, and `RangeWrappedBeforeRangeOperatorIsJoinedWithoutSpace` (now tagged FMT-BREAK-015) pins the other side. |
| 3 | closed | The change doc's *Code fixes* section now has the RH5419 sentence, and its output matches `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` / `…AndItsDot`. |

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no new finding._ I checked FMT-SPACE-030 against its text, its examples, and the cells below. The rule's output was the same in every cell I tried.

**In-clause gaps, punctuation next to a keyword** (`/tmp/aud2/a/p1.cs`, `/tmp/aud2/b/b1.cs`). Each of these gets exactly one space:
- in front of the operand: `select ++i`, `select --i`, `select ^1`, `select *p`, `select (long)x`, `select +x`, `select ~x`, `select !bs[0]`, `select 'c'`, `select @$"…"`, `where !(x > 0)`, `group x by (x)`;
- behind the operand: `as List<int> descending`, `as int[] descending`, `s! descending`, `s! equals t`, `} descending` (a switch expression).

**Gaps between clauses.** Each of these gets exactly one space:
- behind a type: `as List<int> where`, `as int[] where`, `as (int, int)? where`, `x is int? select`;
- behind a closing token or a literal: `""" select`, `'a'.ToString() select`, `default(int) into`, `checked(x + 1) into`, `(x, x) into`, `}[0] into`, `typeof(int[]) into`, `(() => x) into`, `xs[^1] into`, `xs[..] into`, `$"""a{x}""" into`, `o.GetType() into`, `(from y in xs select y) into`;
- behind a postfix operator: `i++ where`;
- in chained continuations: `into z select z into w select (w)`.

**Where an earlier rule decides.** `descending , x` became `descending, x`, which is FMT-SPACE-004's decision.

**Stability.** A second pass leaves the output unchanged. The CRLF copy gives the same output as LF.

**Analyzers.** `apply-fix.sh` for RH6001 to RH6024 on the formatted output reports no diagnostic under LF or CRLF.

**Multi-line layout.** `select new { x }into t` and `x switch { _ => 1 }descending` are laid out over several lines. The anonymous object in audit 1's `on new { x }⏎equals …` was laid out the same way. That layout is not this rule's and not this repair's.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Space next to a keyword inside a clause (FMT-SPACE-030, first sentence) | `QueryKeywordSpacingRule.DesiredSpacesAfter` → `JoinedGapUtilities.IsQueryKeywordGap(left, right)`, which asks whether one of the two tokens is a keyword whose own clause (`GetQueryClauseOfKeyword`) holds the other token | The join: `GetGap` returns `QueryKeyword` from the same `IsQueryKeywordGap`, but only when no other gap family claims the pair. The refusal: `PrecheckPhase.JoinedGap` reads `GetGap` | Same predicate. The spacing rule also fires where another family claims the pair. That changes no output, because a space decision is independent of which family joined the gap, and every earlier spacing rule still decides first | holds |
| Space in front of a keyword that starts a later clause (FMT-SPACE-030, second sentence, 17B) | `IsKeywordStartingALaterClause(right)`: `right.Parent` is a `from` clause whose parent is `QueryBodySyntax`, or `join`/`let`/`where`/`orderby`/`select`/`group` and the token is that clause's keyword, or a continuation's `into` | FMT-BREAK-048 *Inside one clause*: the line-break phase does not join these gaps, because `IsQueryKeywordGap` is false there. FMT-UNSUP-017 *These gaps only* keeps a comment there supported. FMT-SPACE-030's keyword list | The same set of keywords. The first `from` is excluded because its parent is `QueryExpressionSyntax`. A nested query's first `from` is excluded the same way (`(from` stays tight, tested). The `where` of a generic constraint has another parent (`TypeParameterConstraintClauseSyntax`), so it is not matched. The gap behind a continuation's name (`into z⏎where`) is neither joined nor refused, and on one line it gets the space | holds |
| Rule order (FMT-SPACE-002) | `SpacingPolicy._rules`: the new rule is appended last | FMT-SPACE-002's order, which ends with FMT-SPACE-030; FMT-SPACE-030 *An earlier rule first* | Same order. The comma behind `descending` (FMT-SPACE-004) and the space behind the query `in` (FMT-SPACE-024) decide first. No earlier rule decided any other probed pair | holds |
| Line breaks in a gap | `HorizontalSpacingRewriter` / `AreSeparatedByEndOfLine` (unchanged) | FMT-SPACE-030 *Written on one line or joined*; FMT-SPACE-001 | A clause on its own line, a clause behind an `#if` group, and a clause behind an end-of-line `//` comment keep their line breaks. This is tested | holds |
| FMT-BREAK-015 postfix exception (decision 16) | `ListElementInteriorJoinRewriter.IsOperatorWrap`, `PostfixUnaryExpressionSyntax` arm (unchanged) | The FMT-BREAK-015 text | Text and code agree, and both match `main` | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which gaps lie next to a query clause's keyword inside a clause | `rg "IsQueryKeywordGap\|IsQueryKeywordOfClauseHolding"`: `JoinedGapUtilities.IsQueryKeywordGap` only. Its consumers are `GetGap` (join and precheck) and `QueryKeywordSpacingRule` (space) | one owner. Decision 20 extracted it so that there is no copy |
| Which keyword starts a later clause | `QueryKeywordSpacingRule.IsKeywordStartingALaterClause` only. `rg "QueryBodySyntax\|QueryContinuationSyntax"` in `src` also finds `QueryClauseContributor`, which walks `body.Clauses` and aligns each clause's first token that starts a line (a column, not a space). It also finds `SyntaxIndentationUtilities` (indentation scope), `SwitchCaseBraceRewriter` (a descent stop), and the analyzer's range-variable naming (symbols). Those are different decisions | one owner |
| Space next to a query keyword | `QueryKeywordSpacingRule`. The space behind the query `in` stays `PrefixKeywordSpacingRule`'s, which runs earlier and gives the same value. `rg` in `src/Reihitsu.Analyzer` finds no analyzer that reports query keyword spacing | one owner (closes audit 1's "missing decision") |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `QueryKeywordSpacingTests`: the three spec examples, `KeywordInFrontOfPunctuationGetsOneSpace`, `KeywordBehindPunctuationGetsOneSpace`, `JoinedGapNextToPunctuationGetsOneSpace`, `KeywordStartingAClauseBehindPunctuationGetsOneSpace`, `RunNextToAKeywordBecomesOneSpace`, `NestedQueryGapsGetTheSpaceWhileItsFirstFromStaysTight`, `QueryWhereverItStandsGetsTheSpaces`, `QueryInAFieldInitializerAndAnExpressionBodyGetsTheSpaces`, `CommentBetweenTwoClausesKeepsItsPlaceAndTheKeywordGetsTheSpace` | Exact output under LF and CRLF, a stable second pass, and phase stability | Any glued keyword, a double space, a moved comment, or an unstable pass | `AssertRuleResult` | adequate. Every member audit 1 listed as failing is a row, and the 17B boundary, the postfix case (decision 19), and the comment case (decision 18) have rows too |
| `QueriesWithOneSpaceNextToEveryKeywordStayUnchanged`, `ContextualKeywordUsedAsANameOutsideAQueryStaysTight`, `ClauseOnItsOwnLineBehindPunctuationStaysUnchanged` | Fixed point: input equals output | A space added outside a query clause, or a line joined between clauses | `AssertRuleResult(input)` | adequate. They cover the other side of the predicate (FC-003) |
| `EndOfLineCommentBetweenTwoClausesKeepsTheLineBreak` | The line break behind `// c` stays | The two lines are joined | `AssertLineBreakIsKept` | adequate. The `front` text is unique in the input |
| `CommentInAGapInsideAClauseNextToPunctuationIsUnsupported`, `DirectiveInAGapInsideAClauseNextToPunctuationIsUnsupported` | Refused with the query-keyword reason at the trivia | A different reason or location, or the input is formatted | `AssertUnsupportedFor` | adequate |
| `FormatNodeOnAQueryExpressionWritesTheSpaces` | A detached `QueryExpressionSyntax` gets the same spaces as a whole document, under LF and CRLF | A different string | exact `Assert.AreEqual` | adequate (FC-028) |
| `RH5403…VerifyFixWritesTheSpaceBehindAQueryKeywordInFrontOfPunctuation`, `…InFrontOfAQueryClauseBehindPunctuation` | The fix writes the change doc's text under LF and CRLF, and re-analysis is clean | `select(x, x)` or `(x > 0)select x` in the fixed code | `Verify` | adequate. Fix All is covered by the class's existing `GetFixAllScenario` |
| `ListElementInteriorJoinTests.RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` | The line break behind a postfix operator in front of `..` stays | The range is joined | `AssertLineBreakIsKept` plus a second pass | adequate (see hint 1) |

### Visible output is decided
Each expected value the round adds is covered:
- The in-clause spaces are covered by answer 16A.
- The spaces between clauses and the first-`from` exclusion are covered by answer 17B.
- The comment case is covered by decision 18, taken under the standing instruction (answer 7). It is recorded in change-doc entry 17 and in `00-lead.md`.
- The postfix neighbour (`arr[0]++ where`, `s! into`) is covered by decision 19, taken under the standing instruction (answer 7). It also follows from 17B's "one space in front of the keyword that starts a clause".
- The RH5403 rows are covered by the change doc's *Code fixes* section under 16A/17B.
- The FMT-BREAK-015 rows are `main`'s output (decision 16).

No rule page changed.

### Failure classes dismissed
- FC-001, FC-002, FC-003: see *Guard scope*. Both sides of each predicate are tested: a word name outside a query, a clause on its own line, the first `from`, and a nested query's first `from`.
- FC-004, FC-005, FC-019, FC-020, FC-021: the rule writes whitespace only and moves no trivia. Inside a clause, a comment or a directive is refused (tested). Between clauses, a `/* */` comment stays in place (tested), an end-of-line `//` keeps its line break (tested), and an `#if` group keeps its lines (tested). The `/** */` comment between clauses is moved by documentation-comment handling, also on `main`. That is already follow-up candidate 9.
- FC-006, FC-022, FC-023: a space next to a keyword cannot change a token. Every probe input that compiled also compiled after formatting. Raw, verbatim, interpolated, and interpolated raw strings are tested or probed.
- FC-007, FC-008, FC-009, FC-030, FC-043: no code-fix code changed. RH5403 converges in one pass (tested), and only the spaces inside the node it formats change.
- FC-010, FC-017, FC-033: tests run under LF and CRLF with a second pass. My CRLF probe gives the same output as LF.
- FC-011: no loop was added.
- FC-012: the line-break phase runs before the spacing phase and writes the minimal separator; the spacing phase adds the space. The indentation phase measures after both (FMT-PIPE-001). A second pass leaves every probe unchanged.
- FC-013, FC-014: `apply-fix.sh` RH6001 to RH6024 on the output gives no diagnostic. No analyzer reports query keyword spacing. A rule that reports the glued input is not this class (P11).
- FC-015, FC-016: see *Policy ownership*. I enumerated audit 1's finding-1 class again on its three axes (side, keyword, neighbour), plus the 17B boundary axis, and found no failing member.
- FC-018, FC-036: no rename.
- FC-024, FC-025: no declaration shape involved.
- FC-026: the rule decides each pair by its two tokens and never re-resolves a token.
- FC-027, FC-039: queries in an argument, a lambda body, an interpolation hole, a parenthesized expression, a `return` statement, a field initializer, and an expression body are tested. Nested queries are tested and probed.
- FC-028, FC-041: tested through `FormatNode` (detached) and through RH5403's `FormatNodeInDocumentAsync`. The rule reads only the two tokens and their parents.
- FC-029: no paired layout.
- FC-031: the summaries of `QueryKeywordSpacingRule`, `IsKeywordStartingALaterClause`, `IsQueryKeywordGap`, and `SpacingPolicy._rules` describe the code. There is no `TODO`, no commented-out code, and no tracker number.
- FC-032, FC-035: `git diff 7aaf591 HEAD -- src tests` is empty, so the implementer's full runs (formatter 8581, analyzer 13869, architecture 282, CLI 482 + 1 skipped) and the cleaner's Release build at 6521e50 (0 warnings) are of this code. The tests were written at 5327097 before the rule existed, and 58 of them failed on spaces only.
- FC-034: audit 1's reported inputs were rerun verbatim (*Previous findings*).
- FC-037: no comment-only change claims proof in this round.
- FC-038, FC-040, FC-042: the rule produces no comment or directive, so it cannot create a refused shape. Nothing new is declared unsupported in this round, so no guard became dead.
- FC-044: the rule models no computed result. It reads parents from the syntax tree.
- *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*: no token is removed, moved, or built, and nothing is picked by position.

### Architecture findings
_None._

### Hints
1. `RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak`'s null-forgiving row (`values[index!⏎..end]` with `System.Index? index`) does not compile: `scripts/compile-fixture.sh /tmp/aud2/c` reports CS0029, "Cannot implicitly convert type 'System.Range?' to 'int'". The kept line break is a syntactic decision, so the row still pins FMT-BREAK-015. A compiling form exists, for example an operand of a nullable reference type with an implicit conversion to `Index`, if the test implementer wants the row to stand for code users can build.
2. `sdd/formatter-architecture.md`'s precheck row says the gaps of FMT-UNSUP-017 are stated once in `JoinedGapUtilities.GetGap`, "which the line-break phase's joins read as well". The horizontal-spacing phase now reads the query-keyword part through `IsQueryKeywordGap` too. The sentence is not wrong, only incomplete.

### Follow-up candidates
_None._ The `/** */` comment case between clauses is already candidate 9 in `00-lead.md`.

## thoenissen/Reihitsu#1905

### Scope
As under thoenissen/Reihitsu#1927.

### Previous findings
#3 closed: the RH5419 sentence is in the change doc's *Code fixes* section, and its output matches the existing tests.

### Findings
_N/A — no new finding._ The round changed no code for this issue. The name-separator join is byte-identical to fcb5679, so audit 1's evidence stands.

### Guard scope, Policy ownership, Assertion adequacy, Failure classes dismissed
Nothing new in this round. Audit 1's tables stand.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1875

### Scope
As under thoenissen/Reihitsu#1927.

### Previous findings
#2 closed. It was listed under thoenissen/Reihitsu#1927's table because the list-element ownership is shared; the evidence is there.

### Findings
_N/A — no new finding._ The postfix join (FMT-BREAK-053) did not change in this round.

### Guard scope, Policy ownership, Assertion adequacy, Failure classes dismissed
See thoenissen/Reihitsu#1927 (the FMT-BREAK-015 rows) and audit 1.

### Architecture findings
_None._

### Hints
See thoenissen/Reihitsu#1927, hint 1.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1876

Nothing in this round. The round changed no code, spec, or test for this issue, and audit 1's pass stands.

## Whole run

- State: the checkout is ab531045139d19e711dfce59288ef2ee54e18db1. `git ls-remote origin refs/heads/main` gives c9a7d5d5e4fc2564e21714af3feda4f2cc993727, and `git merge-base --is-ancestor` confirms it is merged. The repair diff fcb5679..ab53104 matches the handovers. Production code changed in `JoinedGapUtilities.cs` (+16/−2), `SpacingPolicy.cs`, and the new `QueryKeywordSpacingRule.cs` (`20-implementer.md`). Tests changed in `QueryKeywordSpacingTests.cs` (new), `RH5403…Tests.cs`, and `ListElementInteriorJoinTests.cs` (`19-test-implementer.md`). The specs and change doc match `17`, `18`, and `21`. No source or test file changed after 7aaf591.
- `scripts/lane-check.sh behavior-change --head HEAD`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Commands:
  - `scripts/compile-fixture.sh` on `/tmp/aud2/a`, `/tmp/aud2/b`, and `/tmp/aud2/c`. The only errors are unrelated to spacing (CS0227 unsafe, CS1931), apart from CS0029 in `/tmp/aud2/c`, which is hint 1.
  - `scripts/format.sh` on `/tmp/aud2/a/p1.cs` (twice: stable), `/tmp/aud2/crlf/p1.cs` (same as LF), `/tmp/aud2/b`, and `/tmp/aud2/q` (audit 1's inputs).
  - `scripts/apply-fix.sh` RH6001 to RH6024 on `/tmp/aud2/fixout`: no diagnostic.
- I re-ran no tests, because no finding turns on a test result.
