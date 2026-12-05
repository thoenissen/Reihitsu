Role: auditor
Commit: fcb567911802b4c4a89b43e4e28f647f84a7a089
Verdict: #1927: findings; #1905: pass; #1875: pass; #1876: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, the accepted change doc `sdd/changes/2026-12/unowned-gap-joins.md`, the handovers `01` to `15`, the spec diff, the production and test diff against `origin/main`, and the issues, which I read with `gh api`.

## thoenissen/Reihitsu#1927

### Scope
Head fcb5679, base `origin/main` c9a7d5d. This is a full audit.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `JoinedGapUtilities.GetGap` → `QueryKeyword`, joined by `ContinuationJoinRewriter` (FMT-BREAK-048: "The join writes the minimal separator"); `SpacingPolicy` has no rule for a query keyword other than the `in` of `from`/`join` (`PrefixKeywordSpacingRule`) | FC-016, FC-027 (the separator class Q15 hit for `foreach`) | – | undecided output | The join glues a query keyword to a neighbouring punctuation token, because the minimal separator between a word and punctuation is none and no spacing rule restores the space (FMT-BREAK-031, FMT-SPACE-002). Input `/tmp/aud/q/q1.cs`, `scripts/format.sh`, stable on a second pass, compiles before and after, and no RH6001/6006/6008/6010/6018 diagnostic: `select⏎(x, x)` → `select(x, x)`, `where⏎(x > 0)` → `where(x > 0)`, `where⏎!bb` → `where!bb`, `select⏎-x` → `select-x`, `select⏎"a"` → `select"a"`, `on F(x)⏎equals F(y)` → `on F(x)equals F(y)`, `on (x)⏎equals (y)` → `on (x)equals (y)`, `on new { x }⏎equals new { x = y }` → `}equals new`, `orderby F(x)⏎descending` → `F(x)descending`, `group F(x)⏎by x` → `F(x)by x`, and (`/tmp/aud/r/r1.cs`) `equals F(y)⏎into g` → `F(y)into g`, `from⏎(int, int) t in …` → `from(int, int) t`. On `main` each line break was kept. The same text written on one line keeps the author's space, so the output depends on where the author broke the line, which is the reason the maintainer gave for 15B. No answer covers it: answers 2B and 11A were shown only identifier neighbours, and the change doc addresses only the `in` ("the `in` of a query clause always follows a range variable's name"). **Class.** Axis *side*: the keyword in front of the gap, or the keyword behind it. Axis *keyword*: `from`, `join`, `where`, `orderby`, `select`, `group`, `by`, `on`, `equals`, the `into` of a join, `ascending`, `descending`, `let`, the continuation `into`, and the `in` of `from`/`join`. Axis *neighbour*: a word, or punctuation (`(`, `[`, `-`, `!`, `~`, `"`, `@"`, `$"`, `'` in front; `)`, `]`, `}`, `!`, the end of a literal behind). **Failing:** every keyword except `in` and `let` behind which punctuation stands (`select`, `where`, `orderby`, `group`, `by`, `on`, `equals`, `from`/`join` in front of a tuple type), and `equals`, `by`, `ascending`/`descending`, and the join `into` behind a punctuation token. **Holding:** every word neighbour (the join writes a space); `in` behind (FMT-SPACE-024) and in front (always a range variable's name); `let` and the continuation `into` behind (always an identifier); in front of `let`, `where`, `select`, `orderby`, `group`, `join`, `from`, and the continuation `into` (a gap between two clauses, not joined). The other new families hold: relational (`o is >⏎-1` → `> -1`, FMT-SPACE-023), `stackalloc⏎[]` → `stackalloc []` (FMT-SPACE-024), `foreach`'s `in` (FMT-SPACE-029), and prefix, postfix, name, rank, and statement `;`, which take no space | Ask as an output question, as Q15 was asked, with these examples: A, a spacing rule that writes one space between a query clause's keyword and a punctuation neighbour, for joined gaps and gaps written on one line alike, as 15B did for `foreach`'s `in`; B, keep the minimal separator (`select(x, x)`) and show it in FMT-BREAK-048's example. Every code fix whose formatted node holds such a query writes the same text |
| 2 | medium | `sdd/specs/formatter/line-breaks.md`, FMT-BREAK-015, against `ListElementInteriorJoinRewriter.IsOperatorWrap` (`PostfixUnaryExpressionSyntax` arm) | FC-001, FC-002 | – | PR-introduced | The run removed "postfix" from FMT-BREAK-015's list of operator wraps that the rule leaves to other owners. It added the gap *in front of* a postfix `++`/`--` (FMT-BREAK-053) to its owners, but nothing for the gap *behind* the operator. The code still treats a postfix operator as an operator wrap on both sides. `var a = xs[i++⏎..j];` (`/tmp/aud/p/p1.cs`) keeps its line break, which matches `main` (main's spec listed "postfix"), while FMT-BREAK-015 as changed demands the join, because the gap lies inside a list element and no other requirement owns it (the `..` of a range is no binary expression). `xs[i⏎..j]` joins. **Class:** the gap behind a postfix `++`, `--`, or `!` in a list element. Every follower other than `..` (a binary operator, `?`, `.`, `?.`, `[`, `(`, `is`, `as`, `switch`, `with`, a comma, a closing delimiter) has another owner, so they hold; `..` fails | Spec text: restore the gap behind a postfix operator among FMT-BREAK-015's exceptions, which keeps `main`'s output. Joining it instead is visible output and would be an output question |
| 3 | low | `sdd/changes/2026-12/unowned-gap-joins.md`, *Visible output changes → Code fixes* | FC-031 (text) | – | same requirement | The change doc names only fixes that gain a joined result or lose their action ("the fixes lose their action only for the refused shapes"). It does not say that RH5419's fix, withheld on `main` for `int I.⏎this[…]` and `int I⏎.this[…]`, is now offered and writes `int I.this[int a, int b] => a;`. The new tests `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` and `…AndItsDot` pin that result. Answer 6A and RH5419-004's unchanged rule decide it (the fix is withheld only when the formatted indexer still spans lines), so the output is covered; the change doc just does not list it. Text only: it cannot reach compiled behavior | Add one sentence on RH5419 to the *Code fixes* section |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Statement `;` refuses only a comment (12B) | `PrecheckPhase.FindTriviaInJoinedGap(gap, …)`: trailing trivia of the token in front, and leading trivia of the `;` (`FindFirstComment`) | `ContinuationJoinRewriter.IsJoinedGap`, `StatementSemicolon` → `WouldJoinAcrossUnjoinableTrivia(previousToken, token)`: the same two trivia lists, comment, directive, or disabled text | Same span. The union gives: a comment is refused, and a directive or disabled text keeps the `;` below it. A comment inside a `#pragma`/`#endif` line is part of the directive trivia, so it is not refused (checked by reading the code) | holds |
| Which `;` is a statement's (FMT-BREAK-051) | `GetSemicolonGap`: the kind of `semicolon.Parent` | FMT-BREAK-051's statement list; FMT-UNSUP-017's statement row; `ForStatementSyntax`/`EmptyStatementSyntax` excluded | Same set (a bodiless `extern` local function is excluded by `ExpressionBody: not null`, and the spec lists only one with an expression body) | holds |
| Expression body `;` refusal (10A, 13A') | `BaseMethodDeclarationSyntax { ExpressionBody: not null }` | The five `ExpressionBodied*Transform`s that call `ExpressionBodyToBlockConverter` (method, constructor, finalizer, operator, conversion); a local function goes through the statement row; properties, indexers, and accessors do not match | Same member set. The converter has no caller outside the pipeline, so every input it meets has passed the precheck on a node that holds the `;` | holds |
| Query keyword (FMT-BREAK-048, decision 3) | `GetQueryClauseOfKeyword` (the keyword is identified through its parent node) plus `clause.Span.Contains(otherToken.Span)`; checked only when no other row matched | Spec: "a keyword of the innermost query clause that holds both". `PrefixKeywordSpacingRule` for the `in` of `from`/`join` | A keyword stands directly in its clause, so "the keyword's clause holds the other token" is the same as "the innermost clause holding both". Traced for nested `from`, continuation `into`, `group … by y⏎into`, and a nested query inside `where` | holds (spacing: finding 1) |
| Name separator in a constraint (single owner) | `GenericConstraintLineBreakRewriter.JoinUnstructuredWraps` skips `GetGap == NameSeparator` | `ContinuationJoinRewriter` joins `NameSeparator`; it runs earlier (`LineBreakPhase` order: 46 before 50) | Same predicate (`GetGap`) | holds |
| List-element ownership | `ListElementInteriorJoinRewriter.IsOwnedGap`: `GetGap is not (None or ParameterModifier)`, `IsOperatorWrap(previous/token)` | FMT-BREAK-015's list of other owners | `GetGap` agrees. The postfix arm of `IsOperatorWrap` excepts the gap behind a postfix operator, which the changed FMT-BREAK-015 no longer excepts | finding 2 |
| Space in front of `foreach`'s `in` (FMT-SPACE-029) | `ForEachInSpacingRule`: `right` is `CommonForEachStatementSyntax.InKeyword` | `GetGapInFrontOf`, `InKeyword` with a `CommonForEachStatementSyntax` parent (the join); `PrefixKeywordSpacingRule` (the space behind `in`) | Same token; the query `in` is not matched by either | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which gaps the line-break phase joins and the precheck refuses | `rg "JoinedGapUtilities.GetGap"`: `PrecheckPhase.JoinedGap.cs:38`, `ContinuationJoinRewriter.cs:144`, `ListElementInteriorJoinRewriter.cs:179`, `GenericConstraintLineBreakRewriter.cs:146`. Each reads the one table. `rg` for the new node kinds in `Pipeline/` found no private copy (`ChainLineBreakRewriter.VisitPostfixUnaryExpression` handles FMT-BREAK-040's `!`; the spacing rules decide spaces, not joins) | one owner |
| Query clause of a keyword | `rg "GetQueryClauseOfKeyword\|JoinIntoClauseSyntax\|AscendingOrDescendingKeyword" src`: only `JoinedGapUtilities` (the analyzer hits are range-variable naming, a different decision) | one owner |
| Join refusal across a directive (statement `;`) | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Core), reached through `LineBreakTriviaUtilities` | the existing owner, reused |
| Space in front of `foreach`'s `in` | `ForEachInSpacingRule` only; `rg InKeyword src/Reihitsu.Analyzer src/Reihitsu.Core` finds no analyzer | one owner |
| Space next to a query keyword | none | missing decision (finding 1) |
| Expression body `;` trivia carry | `ExpressionBodyToBlockConverter.ExtractSignificantTrivia` only | one owner; the comment half is deleted as the change doc lists |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `StatementSemicolonJoinTests.SemicolonOfEveryStatementJoins` and the spec examples | Exact output under LF and CRLF, and a second pass leaves it unchanged | Any other text or an unstable second pass | `AssertRuleResult` | adequate |
| `StatementSemicolonJoinTests.SemicolonBehindAnActiveConditionalGroupKeepsItsLine`, `…PragmaPair…`, `…EmbeddedEmptyStatement…`, `…ForHeader…`; `QueryClauseKeywordJoinTests.GapsNextToNoKeyword…`, `GapBetweenTwoClausesOfANestedQuery…`; `ContinuationJoinTests.GapsOutsideTheListKeepTheirLineBreak` | The line break between the two texts is kept (the requirement leaves the column to FMT-INDENT-034), and the output is a fixed point under both line endings | The line is joined, or the output changes on a second pass | `AssertLineBreakIsKept` (new): the first line that ends with `front`, then the next line, plus `AssertSecondPassIsStable` | adequate for the requirement. It matches the first line ending with `front`, which is unique in every current input (hint) |
| `UnsupportedUnownedGapCommentTests` (each gap × comment, directive, and documentation comment in both modes, each build, statement `;` against a directive, expression body kinds, FMT-UNSUP-003 locality, FMT-UNSUP-005 output) | Refusal with the gap's reason at the reported trivia; supported where the spec says so | Another reason or location, or a refusal of a supported input | `AssertUnsupportedFor`, `AssertSupported`, node-level entry points | adequate |
| `ForEachInSpacingTests` | Exact output for a join and for one-line input, `foreach` and `await foreach`, both deconstruction forms | `)in`, or a double space | `AssertRuleResult` | adequate |
| RH3202–RH3208 and RH3209/RH3210 no-fix tests, RH5403/RH5404/RH5102 fix tests, RH5419 new tests | Diagnostic kept and fix withheld, or the exact fixed code | A fix offered for a refused shape, or a different result | Roslyn verifier (`VerifyNoCodeFixIsOffered`, `Verify`, iterated fix) | adequate |
| `QueryClauseKeywordJoinTests` (all rows) | The keyword joins its neighbour | — | `AssertRuleResult` | adequate for what it covers, but every row has a word neighbour, so finding 1's cells are not represented (FC-016) |

### Failure classes dismissed
- FC-003: both sides are tested for each family (empty statement against statement `;`, `for` header, a gap between two clauses against a keyword gap, a binary operator spelled like a prefix operator, a member-access `.` against a name `.`, and a directive against a comment in front of `;`).
- FC-004, FC-005, FC-019, FC-020, FC-021: every new gap refuses a comment, directive, or disabled text (data-driven tests over each gap, both documentation modes, both builds). The statement `;` join refuses across a directive. No new join moves trivia.
- FC-006, FC-022, FC-023, FC-026: the joins write `CreateJoinSeparator`'s minimal separator (`- -a`, `+ ++x`, `!!b` tested). Every fixture I ran compiled after formatting (`scripts/compile-fixture.sh`). Verbatim identifiers and literals take the same path. `i++ + ++i` is tested.
- FC-007, FC-008, FC-009, FC-030, FC-043: no code-fix code changed. Fixes reach the formatter through `ReihitsuFormatter`. Withholding goes through SHARED-FIX-010 and SHARED-GETONLY-006 (tests listed above).
- FC-010, FC-017, FC-033: tests run under LF and CRLF with a second pass. `/tmp/aud/n/n2.cs` (CRLF), formatted, equals the LF output, and `trace.sh` reports it stable after pass 2.
- FC-011: no loop was added.
- FC-012: the joins run before `LineBreakListRewriter`, `GenericConstraintLineBreakRewriter`, and the chain and binary rewriters. `trace.sh` on `/tmp/aud/a/f1.cs`, `/tmp/aud/b/f2.cs`, `/tmp/aud/q/q1.cs`, and `/tmp/aud/n/n2.cs`: stable after pass 2.
- FC-013, FC-014: RH5113 covers members only, and RH6017–RH6020 and RH6022 were checked by the skeptic. No analyzer reports `foreach`'s `in` spacing or query keywords. `apply-fix.sh` RH6001/6006/6008/6010/6018 on finding 1's output: no diagnostic.
- FC-015, FC-016: see *Policy ownership*. The sibling class of finding 1 was enumerated.
- FC-018, FC-036: no rename.
- FC-024, FC-025: explicit interface specifiers (methods, indexers) are tested. All seven expression-bodied kinds are decided (refused for method, constructor, finalizer, operator, and conversion; statement row for a local function; supported for property, indexer, and accessor).
- FC-027, FC-039: each family is tested in a statement, an argument, a lambda body, an interpolation hole, a switch arm, a pattern, and at top level; a nested query and nested prefix operators are tested.
- FC-028, FC-041: the joins check the root boundary as FMT-BREAK-041's do. The precheck skips a gap whose front token lies outside the node (`NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape`). The node-level entry points refuse the shape. Code-fix tests exercise `FormatNodeInDocumentAsync` for the new joins (hint on `FormatNode`).
- FC-029: no paired key/value layout.
- FC-031: the changed summaries describe the code, except ListElementInteriorJoinRewriter's "postfix", which matches its code but not the changed spec (finding 2).
- FC-032, FC-035: no source or test change after the cleaner's build at 1e0c38c (`git diff 1e0c38c HEAD -- src tests` is empty). My runs used the current tree.
- FC-034: the reported shapes of the four issues are in the spec-example tests.
- FC-037: n/a. The one comment-only change was proven with `verify-text-only.sh` (`12-cleaner.md`).
- FC-038: the only phase that creates a statement `;` is the expression-body conversion. Its comment input is refused (10A), and it now carries no comment. The accessor and get-only conversions produce a property's or accessor's `;`, which is not refused (13A'). `ControlFlowBraceTransform` keeps a comment behind the `;`. `OutputOfTheNewJoinsIsNotUnsupported` covers a second precheck on the output.
- FC-040: `IsCommentTrivia` includes documentation trivia. Tests run in both documentation modes.
- FC-042: the guards that serve only the declared shapes in a phase are deleted (the converter's comment carry). The FMT-STRUCT-012 comment clauses and `GetOnlyMemberExpressionBodyRewriteUtilities.TryRehostExpression` stay because RH3209/RH3210 decide by the same predicate (FMT-STRUCT-012 states this). `ListElementInteriorJoinRewriter.CanJoin`, `GenericConstraintLineBreakRewriter`'s refusal, FMT-INDENT-034, and `BaseTypeListContributor` serve other constructs.
- FC-044: no guard models a computed result.
- *Documentation-comment ownership*, *Both sides of a removed token*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element*: no declaration's first token moves, no token is removed, no code fix builds nodes, and no element is picked by position.

### Architecture findings
_None._ Finding 1 is a missing spacing decision, not a decision owned twice. Finding 2 is a spec sentence out of line with an unchanged code path.

### Hints
- A `//` comment on the last line of a conditional tail (`.Append(2) // debug⏎#endif⏎;`) lies in front of the statement's `;` and refuses the file. Answers 9A and 12B decide it (the question-12 example showed `M() // c⏎;` refused). The PR's review notes could name it, since the conditional tail itself stays supported.
- The expression-body `;` row also refuses a comment for a method whose body the formatter keeps (FMT-STRUCT-025, FMT-STRUCT-007). Answer 10A decides this by member kind.
- `AssertLineBreakIsKept` matches the first line that ends with `front`. A future input that repeats that text could check the wrong line.
- No test formats a new family through `FormatNode` on a detached node. The joins share `ContinuationJoinRewriter` with FMT-BREAK-041, whose node-level test passes, and the code-fix tests cover the document-scoped path.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1905

### Scope
As under thoenissen/Reihitsu#1927.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | see thoenissen/Reihitsu#1927 | | | | RH5419's newly offered fix comes from FMT-BREAK-052 | |

The qualified-name, alias-qualified, and explicit-interface joins hold on every input I ran (`/tmp/aud/b/f2.cs`, `/tmp/aud/n/n1.cs`, LF and CRLF): using directives with a blank line inside the name, a namespace, a base list, a constraint, an attribute's name, an explicit interface specifier (method, `I<T>.`), `typeof`, `new`, a cast, a declaration pattern, and a type argument. The using order follows the names' values (SHARED-USING-004). The constraint has one owner.

### Guard scope
See thoenissen/Reihitsu#1927 (name separator rows).

### Policy ownership
See thoenissen/Reihitsu#1927.

### Assertion adequacy
`NameSeparatorJoinTests`, `UnsupportedUnownedGapCommentTests.NameGapsOutsideAMethodAreUnsupported`, and the RH5404/RH5419 tests: adequate (exact output or refusal under both line endings).

### Failure classes dismissed
As under thoenissen/Reihitsu#1927.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1875

### Scope
As under thoenissen/Reihitsu#1927.

### Findings
_N/A — no finding._ The postfix join holds in a statement, an argument (the list becomes one line), an element access, an interpolation hole, a lambda body, a conditional branch, next to a prefix `++`, and a `for` incrementor. The collection-expression case follows FMT-BREAK-022 as the change doc shows. Finding 2 concerns the gap *behind* a postfix operator, a FMT-BREAK-015 text that this run changed; it is listed under thoenissen/Reihitsu#1927's table because the list-element ownership is shared.

### Guard scope
See thoenissen/Reihitsu#1927.

### Policy ownership
See thoenissen/Reihitsu#1927.

### Assertion adequacy
`PostfixOperatorJoinTests`, the RH5102 fix test: adequate.

### Failure classes dismissed
As under thoenissen/Reihitsu#1927.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1876

### Scope
As under thoenissen/Reihitsu#1927.

### Findings
_N/A — no finding._ `new int⏎[3]`, `new int[3]⏎[]`, `int⏎[]` (field and local), `List<int⏎[]>`, `typeof(int⏎[])`, a cast, `stackalloc⏎int[2]`, and `stackalloc⏎[] { 1 }` (→ `stackalloc [] { 1 }`) give the specified output, stable, under LF and CRLF.

### Guard scope
See thoenissen/Reihitsu#1927.

### Policy ownership
See thoenissen/Reihitsu#1927.

### Assertion adequacy
`ArrayRankSpecifierJoinTests`, `ContinuationJoinTests` (stackalloc rows): adequate.

### Failure classes dismissed
As under thoenissen/Reihitsu#1927.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

- State: the checkout is fcb567911802b4c4a89b43e4e28f647f84a7a089. `git fetch origin main` gives c9a7d5d5e4fc2564e21714af3feda4f2cc993727, which `git merge-base --is-ancestor` confirms is merged. The production diff (7 source files, 2 new: `ForEachInSpacingRule.cs`, `PrecheckPhase.JoinedGap.cs`) matches `08-implementer.md`, `11-implementer.md`, and `12-cleaner.md`.
- `scripts/lane-check.sh behavior-change --head HEAD`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Commands: `scripts/trace.sh` on `/tmp/aud/a/f1.cs`, `/tmp/aud/b/f2.cs`, `/tmp/aud/q/q1.cs`, and `/tmp/aud/n/n2.cs`: each stable after pass 2. `scripts/format.sh` on `/tmp/aud/bout`, `/tmp/aud/q*`, `/tmp/aud/r`, `/tmp/aud/s`, `/tmp/aud/n`, and `/tmp/aud/p`. `scripts/compile-fixture.sh` on the inputs and outputs: all compile. `scripts/apply-fix.sh` RH6001/RH6006/RH6008/RH6010/RH6018 on `/tmp/aud/qout`: no diagnostic.
- I re-ran no tests: no finding turns on a test result, and I trusted the roles' results (formatter 8508, analyzer 13865, and architecture 282, all passing, at 70cefaf; Release build at 1e0c38c with 0 warnings).
