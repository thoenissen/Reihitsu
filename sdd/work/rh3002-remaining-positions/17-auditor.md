Role: auditor
Commit: 90f591d68afc001fccd9037c6b787749fa4472a3
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used.

## Scope

- Head: 90f591d68afc001fccd9037c6b787749fa4472a3. The checkout matches it, and the working tree was clean.
- Base: `origin/main` 268afcfff042a68f619c226a8e05464e40d7a881. `git fetch` confirms this SHA, and it is an ancestor of the head.
- Repair delta against d50e2c6b49debd5b34d5331726d04f5581a0af32 (audit 10), repair round 1. The repair stays within RH3002: the catch of `ParsesAsWrittenWithoutParentheses`, the RH3002-004/013/014 spec text, the change doc, and two test files. Scope did not grow.
- The diff matches handovers 11 to 16. `scripts/lane-check.sh behavior-change`: confirmed.

Probes ran under `/tmp/aud17`. `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`; it ran on the head build and on a temporary worktree of `main` 268afcf, which I removed afterwards. Every `diag` run covered LF and CRLF, and the two gave the same result.

Probe fixture: `var s = <expr> + a + a + … ;`, where `<expr>` is
`F(from p in xs select a + (p) into g select g) + F(from p in xs select -(p) into g select g) + F(from p in xs select a * ((p)) into g select g) + F(from p in xs select a..(p) into g select g) + F(from p in xs join q in ys on p equals b + (q) into g select g) + F([(a) + b, (a).ToString()])`.
- `shallow/S.cs`: a chain of 2 terms.
- `deep/D.cs`: a chain of 100 000 terms.

| Pair | main, shallow | main, deep | head, shallow | head, deep |
|---|---|---|---|---|
| `a + (p) into` | reported | reported | reported | **kept** |
| `-(p) into` | reported | reported | reported | **kept** |
| outer `((p))` in `a * ((p)) into` | reported | reported | reported | **kept** |
| inner `(p)` in `a * ((p)) into` | reported | reported | reported | reported |
| `a..(p) into` (range operand, new in this run) | kept | kept | reported | **kept** |
| `equals b + (q) into` | reported | reported | reported | **kept** |
| `[(a) + b` (operand at an element start) | reported | reported | reported | **kept** |
| `(a).ToString()` (receiver at an element start) | reported | reported | reported | **kept** |

## Previous findings

- **#1: closed.** With 100 000 terms, every member it listed is now kept: the `..` element, the `with (` element, the `with (` receiver at an element start, and the RH3002-014 lambda-body follow. The other RH3002-014 follows are kept as well. `…DeepStatementTests` pins them.
  - The repair's fallback keys on position, not on the two requirements' content conditions. So it holds for every member by trace: `[(with(5)) + 1]` is kept, and so are the `group … by (k) into` and `join … into` follows.
- **#2: closed.** RH3002-004 now states the refusal. Its paragraph (name — simple, qualified, aliased, or generic — then `*` tokens, then an identifier, whatever follows) matches `WouldStartDeclaration`: `ScanName` takes `::`, `.`, and type argument lists, then the `*` loop, then an identifier or contextual keyword. The guard is unchanged code, the output equals `main`, and two `DeclarationReading` tests pin it. Their inputs compile, because the verifier checks compiler diagnostics.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | high | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.ParsesAsWrittenWithoutParentheses`, the `catch (InsufficientExecutionStackException)` (lines 833–838). The expected value of `…DeepStatementTests.PairAtTheStartOfAnElementIsNotReportedInADeepStatementWhateverItsContent` (`(a).ToString()`) | FC-001, FC-003 | #1 | undecided output | The repair keeps, by position, every pair at an element start or in front of `into` when the re-parse is refused. That includes the receiver and operand pairs of RH3002-002, which `main` reports at every depth. Decisions 12 and 15 and the change doc rest on "the output equals `main`"; for these members it does not (table under *Scope*). **Counterexample:** `var s = F(from p in xs select a + (p) into g select g) + a + a + …` (100 000 terms). `main` reports `(p)`; the head reports nothing. **Members that fail** (reported on `main` and on head-shallow, kept on head-deep): the right operand of a binary operator in front of `into` (`a + (p)`, `equals b + (q)`), the operand of a prefix operator in front of `into` (`-(p)`), the outer pair of a nested operand in front of `into` (`a * ((p))`), an operand at an element start (`[(a) + b]`), and a receiver at an element start (`[(a).ToString()]`, asserted unreported by the test named in *Location*). The range right operand in front of `into` (`a..(p)`) is new in this run, so it equals `main`, but it contradicts RH3002-002 (#4). **Members that hold** (equal `main`, because the position is new in this run): `[(a)]`, `[(a + b)]`, `select (p + 1) into`, `equals (q) into`, and the RH3002-013/014 members of #1. Every one of these pairs can be removed without changing the parse or the meaning, so a diagnostic that `main` shows disappears. No maintainer answer, unchanged requirement, or answered pattern decides that. | Refuse narrower, by the cause the requirements name, so that no output is in question: in the fallback, keep a pair only when its content meets RH3002-013's own condition (the first token, through inner pairs, is `..` or `with` followed by `(`), or RH3002-014's (a query ends at the content's last token along the right spine the requirement lists). Both are cheap syntactic checks, and this is spec author 11's alternative. Revert the two stack-depth paragraphs, and the change-doc section, to match. Otherwise ask the maintainer whether these pairs, which `main` reports, may go unreported in statements too deep to read again. Either way, the lead decides it as a repeat of #1 (*Architecture findings*). |
| 4 | medium | `sdd/specs/analyzer/RH3002.md` RH3002-002 (line 330), its "unless RH3002-004, RH3002-012, or RH3002-013 applies", against the new stack-depth paragraph of RH3002-014 (line 1642). Change doc `rh3002-remaining-positions.md`, lines 503 and 507 | — (spec consistency) | – | PR-introduced | RH3002-014's new paragraph keeps a pair in front of `into` "whatever its content". RH3002-002 still requires reporting a receiver or an operand around primary content, and lists no RH3002-014 exception. So two MUSTs contradict each other for `select a + (p) into g`, `select -(p) into g`, `select a..(p) into g`, and `join … equals b + (q) into g` in a deep statement; the code follows RH3002-014. Before the repair, RH3002-014 applied only to content that ends in a query, which RH3002-002 never reports, so no exception was needed. The change doc's line 507 ("for these positions the output equals `main`") is false for the members of #3. Line 503 overstates the `using` claim ("where no pair in a `using` resource is reported"): `main` reports the operand `(b)` in `using (a * (b))`. The kept class is what equals `main`. | Follows #3's resolution. If the fallback keeps these pairs, add RH3002-014 to RH3002-002's exception list and correct line 507. If it is narrowed, revert the paragraph. In either case, narrow line 503 to the pair whose `(` is the first token of the resource. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Fallback, element start (new) | `OpenParenToken.GetPreviousToken()` is `[` or `,` with parent `CollectionExpressionSyntax` | RH3002-013, stack-depth paragraph: "`(` is the first token of an element". | Exact: separators and `[` of the list belong to `CollectionExpressionSyntax`, and the `,` inside a `with(…)` element or the `[` of an element access is excluded. | ok against RH3002-013 |
| Same | Same | RH3002-002, which reports receivers and operands around primary content and is excepted by RH3002-013; `main`'s output | Wider than `main` (#3) | finding #3 |
| Fallback, `into` (new) | `CloseParenToken.GetNextToken()` is `into` with parent `QueryContinuationSyntax` or `JoinIntoClauseSyntax` | RH3002-014, stack-depth paragraph | Exact; `group … by (k) into` is included, by trace | ok against RH3002-014 |
| Same | Same | RH3002-002, which has no RH3002-014 exception; `main`'s output | Disagree (#3, #4) | findings #3, #4 |
| `using` resource declaration reading | `OpensDeclarationPosition` (`UsingStatementSyntax.Expression`, climbing while the node starts with the pair's `(`), then the `WouldStartDeclaration` token model | RH3002-004, new `using` paragraph | Agree (#2 closed) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Keep RH3002-013/014 pairs | The re-parse in `ParsesAsWrittenWithoutParentheses` decides by the parser. Its `catch` now decides by token position. `rg InsufficientExecutionStackException src` finds that catch as the only one in the analyzers; the formatter and Core hits are their own guards. | Two statements of one decision that differ by input (#3). See *Architecture findings* |
| Token navigation | The new catch uses Roslyn's `GetPreviousToken()` and `GetNextToken()`. The rest of the file uses `Reihitsu.Core/SyntaxTokenNavigationUtilities` 6 times; 39 analyzer files use Roslyn's navigation. | The results are equal by the helper's contract. The cost per refused pair is dominated by the failed `ReplaceNodes`, which already visits the same child lists, so the order is unchanged. Not a finding |
| `using` declaration reading | `OpensDeclarationPosition` and `WouldStartDeclaration` only | One owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeepStatement`: `PairAroundAWithInvocationAsAnElement…`, `…RangeWithoutLeftOperand…`, `…WithInvocationAsTheReceiver…` | RH3002-013 pairs are kept at 100 000 terms | A pair reported, or AD0001 | `AssertReportedPairsAsync`: exact spans in document order, no other diagnostic, 60 s bound | Adequate. Each of these would also pass if the re-parse ran, so the evidence that the refusal fires comes from the "whatever its content" siblings at the same depth |
| `PairAtTheStartOfAnElementIsNotReportedInADeepStatementWhateverItsContent` | Every element-start pair is kept | A pair reported | Same | Asserts an undecided value for `(a).ToString()` (#3) |
| `PairInFrontOfIntoIsNotReportedInADeepStatementWhateverItsContent`, `PairInFrontOfIntoAroundContentEndingInAQuery…` | Pairs in front of `into` are kept | A pair reported | Same | Adequate for whole-expression pairs. No operand member in front of `into` is pinned; that depends on #3 and #4 |
| `PairThatDoesNotStartAnElementIsReportedInADeepStatement`, `PairInAQueryClauseThatNoIntoFollowsIsReportedInADeepStatement` | Boundary: pairs outside the two positions are still reported under refusal | A pair kept | Same | Adequate (FC-003) |
| `PairsAtTheStartOfAnElementAndInFrontOfIntoAreReportedInAShallowStatement` | Boundary: the same pairs at ordinary depth are reported | A pair kept | Same | Adequate |
| `ChainLength = 100000` | The refusal is reached | Tests pass without the refusal | — | Checked: the class passes 9/9 also with `DOTNET_DefaultStackSize=800000` (hex, 8 MB) and `DOTNET_TieredCompilation=0` (`--no-build` focused run). Adequate |
| `DeclarationReading`: `ParenthesesOpeningAUsingResourceShapedLikeAPointerDeclarationAreNotReported` | The RH3002-004 example, verbatim, input and output | A missing or extra span, or a different fixed text | `Verify(source, fixed)` with compile check | Adequate |
| `…ShapedLikeADeclarationAreNotReportedWhateverFollowsTheName` | `using ((a * b + c))` and `using ((a < b > c))` are kept | Any diagnostic | `Verify(source)` with compile check | Adequate |

## Failure classes dismissed
- **FC-002:** "first token of an element" and "directly followed by `into`" are explicit token conditions.
- **FC-004, FC-005, FC-019 to FC-021, FC-022, FC-023, FC-026, FC-030:** the fix path (`CreateReplacement`, `IsFixable`) is unchanged, and the repair only keeps more pairs. For FC-026, Fix All is unchanged.
- **FC-006, FC-007, FC-008, FC-009:** keeping more pairs cannot make a rewrite change meaning or fail to converge. In a deep statement, the inner pair of `[((a))]` and of `select ((p + 1)) into` is reported, the outer one kept, and the fix leaves one pair, which stays kept on the next pass.
- **FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043:** no formatter or precheck change, and RH3002 is not a layout rule.
- **FC-015, FC-016:** see *Policy ownership*.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-024, FC-025, FC-027:** no declaration kind is involved. The parents of the two fallback positions are enumerated in the table under *Scope*.
- **FC-031:** the summary and `<returns>` of `ParsesAsWrittenWithoutParentheses` and the new inline comment describe the new catch. `IsWholeExpressionPosition`'s summary still holds. No `TODO`, no tracker numbers.
- **FC-032:** every probe ran on fresh builds of head and `main`.
- **FC-033 to FC-035:** this is not a bug reproduction, and the expected values came from the spec (handover 12).
- **FC-037:** not applicable.
- **FC-044:** the fallback does not model a computed result. It is a position check standing in for the parser (#3).
- **FC-045:** no type is read.
- **FC-046:** the catch adds O(width) navigation per refused pair. The failed `ReplaceNodes` already costs O(depth + width) for that pair, so the growth class is unchanged. The list-length cost is the existing follow-up.

## Architecture findings

#3 repeats #1's class:
- **Decision:** whether a pair is kept or reported when the re-parse cannot run.
- **Components:** `ParsesAsWrittenWithoutParentheses`'s stack fallback, and the position requirements it stands in for (RH3002-002, RH3002-013, RH3002-014).
- **History:** audit 10 found the fallback reporting what RH3002-013/014 keep. The repair restated the decision by position, so the fallback now keeps what RH3002-002 and `main` report.

The fallback is therefore a second owner of the parse-safety decision (decision 11), drawn by a different input fact than the re-parse.

**Inputs:** the table under *Scope*.

## Hints
- `…DeepStatementTests` compiles its input without references, with `F(object)` taking a collection expression, so the code does not compile semantically. RH3002 is a syntax-tree action, so the asserted spans do not depend on it.

## Follow-up candidates
_None._
