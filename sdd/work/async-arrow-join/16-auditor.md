Role: auditor
Commit: e01569762cb941f7134f5879883224c980151429
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 11–14), `10-auditor.md`, and `11`–`15`.

## Scope

- Head: `e01569762cb941f7134f5879883224c980151429`. The checkout is the head, and the working tree is clean.
- Base: `origin/main` and `git ls-remote origin refs/heads/main` are both `82ad10a2c30e1a1603e41304ae30065b9e929774`. `git merge-base --is-ancestor` confirms it is merged. `scripts/lane-check.sh behavior-change` reports `confirmed`.
- **Repair delta** against `99517201babe5d21b6beb9f9dc3e7df4cb05521f`. The delta holds one private guard in the RH5110 provider (+41 lines), the `LineBreakPhase` summary, 10 tests, RH5110-003, FMT-PIPE-014, FMT-PIPE-035, and the change doc. The diff is the one `11`–`15` describe. The scope did not grow into an unrelated surface. The spec changes reword RH5110-003's refusal and its scope pointers, so I audited them together with the guard.
- **Fixtures.** They are under `/tmp/aud16/fx/`, outside the repository. I ran `scripts/apply-fix.sh RH5110` on the head and on temporary detached worktrees of `99517201` and of `main`, under LF and CRLF, and removed the worktrees afterwards.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | r10 (`M`) and r11 (`N`) are withheld now, and the verbatim example test pins both. `O` and `R` are pinned too. r2 (`Q`) is offered with the result the test pins, and the change doc lists it. One more member of #1's class, which `10` did not enumerate, also holds now: `int V<T>() where T : class⏎→=> Bar(@"a⏎b");` was offered on `99517201`. It is withheld on the head, as on `main`, because the later line inside the verbatim string holds text, so it moves by SHARED-FIX-013. |
| 2 | closed | FMT-PIPE-014 names "the `]` of an indexer's parameter list". |
| 3 | closed | The `LineBreakPhase` summary reads "the layout of the arrow of every expression-bodied member". `TEXT-ONLY PROOF: PASS` is quoted in `14`. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `HoldsTabOnFirstLineOfAPartThatSpansLines` applied to the code in front of the first clause and to a body; `sdd/changes/2026-12/async-arrow-join.md`, *When the RH5110 code fix is offered*; `RH5110…CodeAroundTheClausesTests.cs` | FC-003, FC-017 | – | PR-introduced | See *Finding 4* below. | Keep the guard. It follows decision 11 ("a kept part") and RH5110-003. List the head and body members in the change doc's availability subsection: its lead-in "two availability changes …, both for a tab in front of the expression body" no longer holds. Add a test for one head cell (`c`) and one body cell (`d` or `e`), each of which fails without the new guard. |
| 5 | low | `RH5110…CodeFixProvider.HoldsTabOnFirstLineOfAPartThatSpansLines`, the `KeepsItsColumn` loop; RH5110-003, "or none of its later lines moves" | – | – | PR-introduced | See *Finding 5* below. | Replace the loop with "the part's last token stands on a later line than its first". Trim the summary sentence about lines that keep their column, and drop the spec's unreachable "or none of its later lines moves" clause, or state that it cannot occur. |

### Finding 4

The guard runs on every part from `GetParts`. Besides the expression of an expression body, that is the code in front of the first clause and a block or type body. The repair therefore also withholds fixes there that `main` and `99517201` offered.

Which inputs are affected, as `apply-fix.sh` results (`→` is a tab):

- **c.** `    int x;→int B<T>(int a,⏎                   int b) where T : class => a;` is a member that shares its line with another member, with a tab between them.
- **d.** `    void D<T>() where T : class⏎    /*→*/ {⏎        Foo();⏎    }` has a tab inside a comment in front of a method body's `{`.
- **e.** `class E<T> where T : class⏎/*→*/ {⏎    int x;⏎}` has the same thing in front of a type body's `{`.
- **Fixed on `main` and on `99517201`; `no-fix-offered` on the head.** All three inputs, under LF and CRLF.

What is wrong:

- RH5110-003 now decides these cells ("the code in front of the first clause or the code behind the last clause … anywhere on the line of that code's first token"), so the code is right.
- The change doc lists only the expression-body changes.
- No test pins the new withholding outside the expression. `VerifyNoFixIsOfferedForATabInFrontOfTheFirstTokenOfAHeaderThatSpansLines` puts the tab in the indentation of a header that starts its line. The shared `HoldsTabInFrontOfALineOfAPart` already withholds that case on `main`, as `12` records ("passes"). So no test fails if the guard is narrowed to the expression part.
- Whether a fix is offered is a visible output (`maintainer.md`). Withholding it for this rare class is not an output question, but it is a visible change, and the change doc and the tests both leave it out.

### Finding 5

For every part of RH5110 that spans lines, the last line holds the part's last token (`;`, `}`, or the token behind the closing brace). `KeepsItsColumn` returns `false` for a line that holds a token: `FindTrivia` returns default trivia inside a token, and a line with a column-0 comment in front of a token also moves. So the loop always returns `true` on the part's last line at the latest.

The "has a later line that moves" condition is therefore the same as "spans lines". The loop is dead weight that couples the guard to `KeepsItsColumn`. `12` makes the same point from the test side ("no input has this shape for an expression body"). This cannot change behavior.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A tab on the first token's line withholds the fix (RH5110-003) | `[line start of part.Start, part.Start)` as text, so whitespace, tokens, comments, and literals all count. `part.Start` is the first token's `SpanStart` (`GetTokenRunPart`). | The column the offset is kept from: `KeptParts` measures the part's first token with `ComputeDocumentColumn` from the start of its line. | Same span and same boundary. The guard is wider only in what it counts (a tab in a comment or literal, or in the target's own leading whitespace). The spec's cause covers that, because the visual offset depends on the tab, and decision 14 records it. | agrees |
| The part spans lines, which is the guard's precondition | Lines `firstLine+1 … < part.End` with `KeepsItsColumn == false` | The shared `HoldsTabInFrontOfALineOfAPart`, which skips a part on one line | Equivalent for every RH5110 part (#5) | agrees (dead loop, #5) |
| One-line part (r1, r2) | No later line, so no withholding | SHARED-FIX-013 skips a one-line part, and RH5110-003 offers it | Same | agrees; pinned by `P` and `Q` |
| A tab behind the first token, or between tokens of a later line | Not inspected | RH5110-003: the code's own tab withholds nothing | Same | agrees; pinned by two tests |
| A tab in front of a later line | Not in this guard; the shared `HoldsTabInFrontOfALineOfAPart` decides it, unchanged | SHARED-FIX-013 | One owner per cell | agrees |
| Member separation before the layout (`FormatMemberOnLinesOfItsOwnAsync`) | The guard reads the original document | The separated document can lose a mid-line tab in front of the member (`c`) | The guard can only withhold more, never less | safe side; `c` is part of #4 |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Tab withholding of layout-only fixes | `rg -n "HoldsTabInFrontOf\|KeepsItsColumn" src --type cs`: `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (shared), `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine*`, and the new private `RH5110…HoldsTabOnFirstLineOfAPartThatSpansLines` | The private guard decides a cell no shared owner decides: a tab in front of the first token, also mid-line. SHARED-FIX-013 is deliberately unchanged, and RH5110-003 states RH5110's wider rule. For the first line where the part starts it, the two overlap: the shared helper counts a tab in the whitespace there, and the private guard counts every tab on that line. Both withhold, and neither offers what the other withholds, so they do not conflict. Widening the shared rule is the registered follow-up. Acceptable. |
| Which lines move | `KeepsItsColumn`, reused and not copied | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySpecificationExampleOfATabOnTheFirstLineOfAnExpressionThatSpansLinesWithholdsTheFix` (`M`, `N`, `O`) | No fix for a tab on the first token's line of a multi-line expression | Any action offered for any of the three diagnostics | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate. It failed for `N` and `O` before the guard (`12`). |
| `…TabInFrontOfTheClauseOnTheLineOfTheFirstToken…` (`R`), `…TabInsideAComment…`, `…TabInsideALiteral…` | The same rule for a tab between tokens, in a comment, and in a literal | A fix offered | same | adequate; each failed before the guard |
| `…TabInFrontOfAnExpressionThatSpansLinesBehindALoneArrow` (r9) | Withheld | A fix offered | same | adequate as a characterization; the shared helper already decides it |
| `…TabInFrontOfTheFirstTokenOfAHeaderThatSpansLines` | Withheld for the head part | A fix offered | same | It passes without the new guard, so it does not cover the guard on the head part (#4). |
| `VerifySpecificationExampleOfATabAroundTheArrowOfAnExpressionOnOneLineIsLaidOut` (`P`, `Q`) | One-line expression: offered, exact result | Withheld, or a different text | `VerifyEachCodeFixWithEndOfLine` | adequate; the other side of the boundary |
| `…TabBehindTheFirstToken…`, `…TabBetweenTwoTokensOfALaterLine…`, `…TabInFrontOfAClauseAbove…` | Offered, exact result, tab kept, offset 4 kept (`Foo` 34→11, `3);` 38→15) | Withheld, or a different column | `VerifyCodeFixWithEndOfLine`, LF and CRLF | adequate; I checked the columns by hand |

## Failure classes dismissed

Evidence that is byte-identical to `10-auditor.md` (the formatter, `PropertyLayoutLineBreakRewriter`, `ExpressionBodiedTransformUtilities`, and the formatter tests are unchanged by the repair) is reused for FC-004 to FC-014, FC-018 to FC-030, FC-032 to FC-036, and FC-038 to FC-045. Only the classes the repair can reach are listed here:

- **FC-001.** The guard's span equals the measured span (Guard scope). #1's mismatch is gone.
- **FC-002.** The qualifiers "spans lines" and "in front of that token" are explicit conditions.
- **FC-003.** Both sides are tested on the expression part, but not on the head or body parts (#4).
- **FC-007, FC-008, FC-009.** No result changed: the guard only withholds. The offered cases converge in one iteration, and Fix All is unchanged.
- **FC-015.** See Policy ownership.
- **FC-016.** The siblings checked were the verbatim string (`f`), a tab in front of the target (a member and a local function, both withheld on the head and offered on `main`), the head part (`c`), and a body (`d`, `e`). None fails. The availability changes are #4. The tab in front of a member or a local function is covered by the change doc's "wherever that tab stands".
- **FC-017.** See Assertion adequacy.
- **FC-031.** The new summary and the `LineBreakPhase` summary describe the code. The new summary's sentence about lines that keep their column is true but serves a dead loop (#5).
- **FC-037.** The repair changes compiled code. The comment-only part (#3) is proven by `scripts/verify-text-only.sh` in `14`.
- **FC-044.** The refusal is a plain text scan on the cause and models no column.
- **FC-046.** The scan runs once per part. The loop stops at the first moving line, which at the latest is the part's last line. Cost is linear.
- **Matrix *Tab width across formatter phases*.** The entry-point axis was checked: a tab in front of the target (fixtures `a`, `b`), a tab inside it (`M`, `N`, `O`, `R`), and the whole-document path, which is unchanged. The *What the tab stands in front of* axis was checked: the first token, a comment in front of it (the comment test, `d`, `e`), and a literal. Every cell where the offset would depend on the tab is withheld.

## Architecture findings

_None._ #4 and #5 do not repeat #1's class. The guard now covers the span the offset is measured from. #4 is a gap in documentation and tests for cells the code handles as the spec says, and #5 is a dead condition.

## Hints

- RH5110-003's *Why* explains the first-token rule with "the formatter replaces that tab with four spaces (FMT-TAB-001)". That does not hold for a tab inside a comment or literal (FMT-TAB-003) or for one in the target's leading whitespace (FMT-PIPE-018), which the rule also refuses. The main statement's cause, that the offset depends on how many columns the tab counts, does cover them, so this is wording only.
- `g_head_comment.cs` (`int x; /*→*/ int G<T>(int a,⏎int b) where T : class => a;`) gets no RH5110 diagnostic on `main` or on the head. This is pre-existing and analyzer-side. I did not trace it.

## Follow-up candidates

_None new._ The shared tab-withholding candidate and the rename cleanup are already in `00-lead.md`.
