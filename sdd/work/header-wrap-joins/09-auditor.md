Role: auditor
Commit: 1530c823081bc8dcb02d58a333860c9cca16ee1f
Verdict: #955: pass, text cleanup; #1639: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Fixtures were written under `/tmp/aud-hwj/` (outside the repository); each was formatted with `scripts/format.sh` twice, and the second pass changed nothing (`Formatted 0 of N file(s)`) in every fixture.

## thoenissen/Reihitsu#955

### Scope
Head 1530c82 (checked out, clean tree); base `origin/main` 1251eb0 (`git ls-remote` matches the prompt; `git merge-base --is-ancestor` confirms it is merged). Full audit. The diff is what the handovers describe: production `DeclarationBraceLineBreakRewriter` (+`JoinInitializerKeywordToColonLine`, called in `NormalizeConstructor` before `EnsureConstructorInitializerOnNewLine`), spec FMT-BREAK-055 added and FMT-BREAK-010 clarified, `ConstructorInitializerColonJoinTests` and the RH5417/RH3203 tests.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/specs/formatter/line-breaks.md`, FMT-BREAK-031, the sentence "This holds for every join of the phase: …" | – | – | new mechanism | The enumeration of the phase's joins does not name the run's new join behind a constructor initializer's colon (FMT-BREAK-055), and FMT-BREAK-055 does not say "the join writes the minimal separator (FMT-BREAK-031)" as the other recent join requirements do (FMT-BREAK-048 to -054). The normative first sentence of FMT-BREAK-031 is general, so behavior is decided; only the list is stale. The same list already omitted FMT-BREAK-037 and FMT-BREAK-042 before the run; see #1639's row for the run's FMT-BREAK-037 part. Text only: it cannot reach compiled behavior, diagnostics, or rule metadata. | Name FMT-BREAK-055 in the FMT-BREAK-031 list, or add "The join writes the minimal separator (FMT-BREAK-031)" to FMT-BREAK-055. |

### Check 1 — against the specs
- FMT-BREAK-055 holds for every example and every skeptic cell: join for a colon ending the parameter line, a colon on its own line, blank lines (one and several), a tight colon, a wrapped parameter list, a wrapped argument list, `base⏎(1)` next to FMT-BREAK-039, an expression-bodied constructor, a `/* */` in front of the colon (cells 19, 21); blocked, today's layout kept, not refused for `//` end-of-line, own-line `//`, `/* */` on either line, `/** */`, `#if/#else/#endif`, `#pragma`, and multi-line `/* */` without a counted line break (SHARED-BLANK-008 paragraph). Pinned by the tests in 04 and confirmed by trace of `CollapseTokenToSameLine` (refuses through `WouldJoinAcrossUnjoinableTrivia` on the colon's trailing and the keyword's leading trivia) behind the `AreSeparatedByEndOfLine` filter.
- Extra cells I constructed, not in the tests, all hold and are idempotent: own-line `///`, own-line `/** */`, own-line `/* */`, `#nullable enable` between colon and keyword (blocked, keyword at the continuation indent); tabs plus whitespace-only blank lines behind the colon on an attributed constructor (joined, `: base(1)`); a struct constructor `: this()` and a record's explicit constructor `: this(1)` (joined).
- FMT-BREAK-010 clarification: `EnsureConstructorInitializerOnNewLine` still prepends the line break to a colon that does not start a line, after the join; FMT-BREAK-055's "the gap in front of the colon is not this requirement's" holds (`C(string s) // d⏎: base(1, 2)` unchanged).
- Issue requirements: part 1 is met; part 2 (`where T :⏎class`) already shipped and is now pinned on the issue's exact input (`ReportedWrappedInitializerColonAndWrappedConstraintColonAreJoined`, FC-034). The issue's stale *Actual* block and lane claim are handled in 00-lead decisions 5–6 and 02.
- Code-fix results: RH5417's fix gives the change doc's *After* (exact-output tests, LF/CRLF, each diagnostic and Fix All). RH3203's fix leaves the header as written (SHARED-FIX-006).

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Join keyword onto colon line (FMT-BREAK-055) | `ColonToken.TrailingTrivia` + `ThisOrBaseKeyword.LeadingTrivia` (`AreSeparatedByEndOfLine`, then `WouldJoinAcrossUnjoinableTrivia` inside `CollapseTokenToSameLine`) | `ConstructorInitializerContributor` places only the colon; a kept keyword gets the generic continuation (FMT-INDENT-034). Precheck: `JoinedGapUtilities.GetGap` maps a `ColonToken` only under `BaseListSyntax`, so this gap is not an FMT-UNSUP-017 gap | Same gap, same SHARED-BLANK-008 line-break fact as FMT-BREAK-037/042; comment-blocked cells are formatted, not refused | holds |
| Colon starts its own line (FMT-BREAK-010, unchanged) | `HasLeadingEndOfLine(colon)` after the join | none other | Runs after the join on the rewritten node; the join never touches the colon's leading trivia | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Gap colon → `this`/`base` | `rg -n "ThisOrBaseKeyword" src`: only `DeclarationBraceLineBreakRewriter.JoinInitializerKeywordToColonLine`. `rg -l ConstructorInitializer src/Reihitsu.Formatter src/Reihitsu.Core`: `AttachedPartGapUtilities` (keyword → argument list, FMT-BREAK-039), `RewriteBindingUtilities` (semantic binding), `SingleSpaceSpacingRule` (colon spaces), `ConstructorInitializerContributor` (colon column) — none decides this gap | one owner |
| Join mechanics / unjoinable trivia | `LineBreakTriviaUtilities.CollapseTokenToSameLine` → `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (Reihitsu.Core), shared with every other join | no private copy |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ConstructorInitializerColonJoinTests` (all but the node-level test) | Exact output under LF and CRLF, second pass unchanged, every phase stable, not refused | Any differing character, a lone `:` line, a kept blank line, a refusal | `AssertRuleResult` | adequate |
| `ConstructorInitializerColonJoinTests.JoinAppliesInANodeLevelRoot` | `FormatNode` of the constructor joins and is not refused | `: this(1)` absent or a `:` line alone (trimmed lines) | direct `ReihitsuFormatter.FormatNode` | adequate for what it claims (the join on the detached path); exact columns on the node-level path are pinned by the RH5417 tests through `FormatNodeInDocumentAsync` |
| RH5417 `VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere` | Each fix in turn and Fix All give the change doc's *After* | Different fixed text, a second iteration needed | `VerifyEachCodeFixWithEndOfLine` | adequate (FC-007, FC-008) |
| RH5417 `VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine`, `VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt` | Exact fix result, LF/CRLF | Different fixed text | `VerifyCodeFixWithEndOfLine` | adequate |
| RH3203 `VerifyFixLeavesAnInitializerWrappedBehindItsColonAsWritten` | Fix does not touch the header (SHARED-FIX-006) | Header joined | `VerifyCodeFixWithEndOfLine` | adequate |

### Check 10 — visible output is decided
Every new expected value is covered: the joins by the maintainer's answer Q1 (change doc *Decisions*, 00-lead *Maintainer answers*), the comment-blocked cells by the same answer ("a comment behind the colon keeps today's layout") and FMT-BREAK-001/FMT-BLANK-011, the RH5417 results by Q1, the RH3203 result by SHARED-FIX-006 (unchanged). No rule page changes.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1639

### Scope
As #955. Production `GenericConstraintLineBreakRewriter.JoinUnstructuredWraps` (+ gap `where` → type parameter, under the shared filter), FMT-BREAK-037 changed, `ConstraintClauseWhereJoinTests` and the RH5110/RH5417/RH3202 tests.

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | same as #955's #1 | – | – | new mechanism | The same FMT-BREAK-031 enumeration does not name the joins FMT-BREAK-037 makes, the run's new `where` → type parameter join included, while the expected `where@V : IDisposable` of `VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` (lead decision 8) rests on FMT-BREAK-031 applying to that join. The general first sentence of FMT-BREAK-031 does apply, so the output is decided; the list reads as if it were exhaustive. Text only. | Name FMT-BREAK-037's joins in the FMT-BREAK-031 list (and, while there, FMT-BREAK-042, which the list omitted before the run), or state "the join writes the minimal separator (FMT-BREAK-031)" in FMT-BREAK-037's first step. |

### Check 1 — against the specs
- FMT-BREAK-037's changed first step, judging paragraph, and MUST-NOT-cross paragraph hold for every owner `GetConstraintClauseAdapter` admits (class, struct, interface, record, record struct, union, extension block, method, delegate, local function), a second clause, `default`, `allows ref struct`, a verbatim type parameter, blank lines, both first-step gaps together, a clause wrapped between constraints, and a clause wrapped by a comment behind its colon; and stays unchanged (formatted, not refused) for `//` end-of-line, own-line `//`, `/* */` on either line, stray `///`, `#if/#else/#endif`, `#pragma`, and a multi-line `/* */` without a counted line break.
- "A type parameter kept below `where` … does not wrap the clause": `IsWrapped` inspects only name → colon, colon → first constraint, and the constraint tokens, so a kept `where` gap does not wrap; `TypeParameterKeptBelowWhereByACommentInAClauseWrappedBetweenItsConstraints` pins the other side of the boundary (FC-003).
- Extra cells I constructed, all hold and are idempotent: own-line `///`, own-line `/* */`, `#pragma` between `where` and `T` (blocked); `where /** d */⏎T` and `where⏎/** d */ T` (blocked; the documentation phase relocates the stray `/** */` as on `main`); a `//` behind `)` in front of a wrapped `where` (joined); a second clause written behind the first on one line with its `T` wrapped (`where U : struct` on its own line); `where⏎T // c⏎: class` (the `where` gap joins, the colon is kept and wraps the clause, as FMT-BREAK-037 states); `where // a⏎T :⏎class,⏎new()` (kept type parameter, clause wrapped by its constraints, constraints aligned); tabs and whitespace-only blank lines behind `where` (joined); an extension block's clause on the header line (joined); a Unicode-escaped type parameter `where⏎T` written byte-exact (joined as `where T : class`, the join's separator keeps the two tokens apart; compiles).
- `JoinGaps` precondition (each token in front of at most one gap and behind at most one): the type parameter's single token stands behind the new gap and in front of the name → colon gap; `JoinGaps` composes both edits on that token (`replacements` lookup), and the colon → first-constraint gap is not in the list. Holds.
- Issue requirements: option A implemented as answered (Q2); the issue's exact input is pinned (`ReportedTypeParameterBelowWhereJoinsTheKeywordsLine`); "Blocked by #1631" dropped as met (decision 5).
- Code-fix results: RH5110's fix (method, type, two methods with Fix All, comment-blocked) and RH5417's fix give the change doc's *After*; RH3202's fix leaves the header as written (SHARED-FIX-006). `RH5110…FormatterTests.VerifyFormatterJoinsTypeParameterWrappedBelowWhere` pins that the formatter output is RH5110-clean (FC-013).

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Join type parameter onto `where` line (FMT-BREAK-037 step 1) | `WhereKeyword.TrailingTrivia` + `Name` first token's `LeadingTrivia` (`AreSeparatedByEndOfLine`, `WouldJoinAcrossUnjoinableTrivia`) | Precheck: `JoinedGapUtilities.GetGap` maps `where` only for `WhereClauseSyntax` (query), so a comment here is formatted, not refused; `QueryKeywordSpacingRule` likewise query-only | Same filter as the clause's other first-step gaps; boundary to the query `where` intact | holds |
| Clause wrapped (`IsWrapped`) | name → colon, colon → first constraint, constraint tokens; not `where` → name | `GenericConstraintContributor.AlignConstraints`: colon aligned one level deeper than `where` when first on line; constraints to the first constraint's column; a kept type parameter takes the continuation indent | Spec now states the `where` gap does not wrap; code and summary agree | holds |
| Clause starts its own line (FMT-BREAK-023, unchanged) | `HasLeadingEndOfLine(where)` on the owner after the clause was rewritten | none | Clause rewrite runs first (child visit), then the owner; the new join edits only `where`'s trailing trivia | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Gap constraint `where` → type parameter | `rg -n "WhereKeyword\|TypeParameterConstraintClause" src/Reihitsu.Formatter src/Reihitsu.Core` outside the rewriter: `JoinedGapUtilities:269` and `QueryKeywordSpacingRule:32` (query `where`), `SingleSpaceSpacingRule:66` (colon spaces), `GenericConstraintContributor` (columns) — none decides this gap | one owner |
| Join mechanics | `LineBreakTriviaUtilities.JoinGaps` and the shared unjoinable-trivia predicate | no private copy |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ConstraintClauseWhereJoinTests` (all but the node-level test, owners as DataRows) | Exact output LF/CRLF, second pass, phase stability, not refused | Any differing character or a refusal | `AssertRuleResult` | adequate |
| `ConstraintClauseWhereJoinTests.JoinAppliesInANodeLevelRoot` | `FormatNode` of the method joins across a blank line, not refused | Trimmed line `where T : class` absent | direct `FormatNode` | adequate for what it claims; node-level exact output pinned through RH5110/RH5417 fix tests |
| `VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` (changed by 06) | Join happens; separator is FMT-BREAK-031's | `where @V` or `where⏎@V` | `AssertRuleResult` | adequate; expected value derives from unchanged FMT-BREAK-031/FMT-SPACE-002, not from the implementation (FC-035 checked: `FMT-SPACE-009`, `-012`, `-021`, `-030` do not cover the `where` → name pair) |
| RH5110 four fix tests, RH5110 formatter test, RH3202 test | Exact fix result / analyzer-clean formatter output, LF/CRLF, second pass | Different fixed text, residual RH5110 | `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine`, `VerifyFormatter` | adequate |

### Check 10 — visible output is decided
Joins: maintainer answer Q2. Comment-blocked cells: Q2 ("a comment behind `where` keeps today's layout") and FMT-BREAK-001. RH5110/RH5417 results: Q2. RH3202: SHARED-FIX-006. `where@V : IDisposable`: unchanged FMT-BREAK-031 and FMT-SPACE-002 (lead decision 8; `where@V` on one line stays so on `main`); its spacing question is already a follow-up candidate in 00-lead. No rule page changes.

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None new._ (The `where`-spacing and sibling-header-gap candidates are already in 00-lead.)

## Whole run

### Check 2 — failure classes
Reach the change and were traced or constructed (all hold): FC-001, FC-002, FC-003, FC-004, FC-005, FC-010 (CRLF via `AssertRuleResult`), FC-012 (blank-line phase next to blocked comments; FMT-BREAK-039 next to the initializer join; FMT-STRUCT expression body), FC-013, FC-015, FC-016 (every clause owner from the dispatch; sibling header gaps decided out of scope by Q3), FC-017, FC-019, FC-020, FC-021, FC-023 (verbatim and Unicode-escaped type parameter), FC-026 (two constructors / two methods with the same shape, Fix All), FC-027 (multi-line argument list, wrapped clause, nested local function), FC-028, FC-031, FC-034, FC-035, FC-040 (stray `///` and `/** */` in both gaps).

Dismissed:
- FC-006, FC-022, FC-024, FC-025, FC-029, FC-036 — no token, literal, name, or member kind is rewritten; only trivia in two gaps. FC-025: the expression-bodied constructor is covered by a test because FMT-STRUCT runs first; no other member kind owns either gap.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043 — no code fix changed; fixes that already format the declaration converge in one pass (tests), offering unchanged.
- FC-011 — no loop added.
- FC-014 — no new rule.
- FC-032 — the analyzer results quoted by 05 were gathered on 187848e, the last compiled change; only a test expectation (3f21528) changed afterwards, re-run by 06.
- FC-033 — the reproductions run through the full pipeline and the code-fix surface with the trivia of the issue inputs.
- FC-037 — no text-only claim.
- FC-038, FC-039, FC-041, FC-042 — nothing declared unsupported and the precheck is unchanged; neither join can carry a comment anywhere (a gap with one is not joined).
- FC-044 — no guard models a computed result.

### Matrices
- *Trivia in a gap* (both gaps): none, `/* */`, `/** */`, `#if/#else/#endif` with disabled text, `#pragma`, each on the line of either token and on a line of its own, plus an end-of-line `//`: every cell holds (tests plus my fixtures for the own-line `/** */`, own-line `///`, and `/** */` behind `where`).
- *Parents of the handled node*: `ConstructorInitializerSyntax` has one parent kind; the constraint clause's owners are every member of `GetConstraintClauseAdapter`, each tested; nesting (local function in a method) and form (one line / wrapped) covered.
- *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Tab width*: not applicable — no token is removed or built, no declaration's first token or modifiers move, no element is picked by position, no column is computed (tabs in the gap are removed by the join and were checked anyway).

### Checks 7, 8, 9, 11, 12
- Code quality: two small private methods/entries reusing shared helpers; no new type or public member; `WithInitializer` returns the same node when nothing changed. No duplication.
- Comments: the class summaries, `JoinInitializerKeywordToColonLine`, `NormalizeConstructor`, `JoinUnstructuredWraps`, `IsWrapped`, and the constraint rewriter's remarks describe the new code; `EnsureConstructorInitializerOnNewLine` is unchanged and still accurate. No `TODO`, no tracker reference in added source or test lines.
- Scope: `scripts/lane-check.sh behavior-change` → `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`. No edit outside the run's scope; `sdd/work/` is to be deleted before publishing.
- Cost of special cases: none added; both joins sit behind the shared FMT-BREAK-001 guard. Nothing declared; no FC-042 guard.
- Structure: no structural cause.

### Executed
- `scripts/format.sh` (two passes) over `/tmp/aud-hwj/f/ctor.cs`, `/tmp/aud-hwj/f/where.cs`, `/tmp/aud-hwj/g/u.cs`, `/tmp/aud-hwj/h/w.cs`; `scripts/compile-fixture.sh /tmp/aud-hwj/g/u.cs` → compiles.
- `scripts/lane-check.sh behavior-change` → confirmed.
- No test re-run: no finding turns on a test result.
