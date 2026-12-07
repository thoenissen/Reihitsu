Role: auditor
Commit: 941b03a916a0ecea2a58d9c565a827d27ba000ce
Verdict: #2060: findings; #2061: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Both issue bodies carry a `Cause` section (rewriter order), which is a suspected cause; I ignored it, and nothing below rests on it.

## thoenissen/Reihitsu#2060

### Scope

- Head 941b03a (checked out, clean tree); `origin/main` 1bdd5c1, merged into the head (`git merge-base --is-ancestor`), as the prompt states. Full audit.
- The diff is what the handovers describe: one production file (`src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs`, +42/−18), FMT-BREAK-061 added and FMT-BREAK-012, 014, 020 changed in `sdd/specs/formatter/line-breaks.md`, the ID ledger, the change doc `sdd/changes/2026-12/member-access-join-list-layout.md`, `MemberAccessInsideListElementTests.cs` (new), five code-fix tests, and the run's handovers.
- Fixtures under `/tmp/aud-ljw/` (outside the repository). Formatter runs used the branch CLI and, for comparisons, a CLI built from a temporary `origin/main` worktree (removed afterwards). Each fixture was formatted twice; the CRLF copy of the largest corpus (`p3`) gave the same lines and was stable.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider` (not in the diff) against FMT-BREAK-061; `sdd/specs/analyzer/RH5109.md` RH5109-003 and `sdd/specs/analyzer/RH5102.md` RH5102-003 | FC-015, FC-016 (counterpart of the changed decision) | – | PR-introduced | RH5109's fix builds FMT-BREAK-012's one-parameter-per-line layout itself and keeps each parameter's text as written, so it no longer matches the formatter for the member-access join. Input `void P(int a = K⏎.V, int b = 0, int c = 0)`: RH5109 reports it. `scripts/apply-fix.sh RH5109` gives `void P(int a = K⏎.V,⏎int b = 0,⏎int c = 0)` (LF and CRLF, one iteration). The formatter now gives `void P(int a = K.V, int b = 0, int c = 0)`, and on `main` it gave one parameter per line, as the fix does. The fix's result formatted again keeps one parameter per line, so the layout now depends on whether the user ran the fix or the CLI. RH5109-003's `Why:` says its layout is FMT-BREAK-012's, which FMT-BREAK-061 now contradicts for this input. RH5102 delegates to the formatter, so its result follows (`M(e⏎.B, y, y)` is reported and now fixed to `M(e.B, y, y)`; on `main` the formatter, and so the fix, gave one argument per line). But RH5102-003 still says the fix "puts every argument on its own line". Members: argument lists hold (RH5102 delegates); parameter lists fail (RH5109); attribute argument lists and index lists have no rule that reports the split input (RH5307-001 skips an argument that spans lines). Of the gaps, the in-front-of-first-link gap and the behind-dot gap fail; the inside-operator gap cannot occur in a constant default value. The same divergence already exists on `main` for the FMT-BREAK-047 join (`void P(int a⏎= 1, int b = 0, int c = 0)`: formatter one line, RH5109 fix one per line; `M(x⏎+= 1, y, y)`: RH5102-003's clause is already wrong there). The run extends it to the member-access joins | Lead's decision (see *Architecture findings*). Options: record the divergence as a decision in RH5109's spec and correct RH5102-003's descriptive clause (text only), with a follow-up for the structural fix; or let RH5109's fix delegate the list layout to the formatter as RH5102-003 does, which changes RH5109 fix results and is an output question |
| 2 | low | `sdd/specs/formatter/line-breaks.md` FMT-BREAK-061 (scope paragraph); change doc *Visible output changes* | FC-016 | – | same requirement | FMT-BREAK-061 says an indexer's bracketed parameter list "is joined by FMT-BREAK-058 instead". An indexer list that FMT-BREAK-058 keeps apart, because a comment is inside it, is laid out by FMT-BREAK-012, which now names the FMT-BREAK-061 joins, and the code follows that: `int this[int a = K⏎.V, /* c */ int b = 0] => a;` gave `int this[int a = K.V, /* c */⏎int b = 0]` on `main` and now gives one line, stable (also with four parameters). The output is the one FMT-BREAK-012 as amended demands and answer 2A covers, but FMT-BREAK-061's wording reads as if the indexer case were excluded, and the change doc does not list the changed output. Rare input: a comment inside a parameter list is reported by RH5035 | Spec author: state that an indexer list FMT-BREAK-058 does not join follows FMT-BREAK-012 and so FMT-BREAK-061, and list the shape in the change doc. Text only |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An element of an argument, attribute-argument, or parameter list (and of an indexer list FMT-BREAK-058 leaves apart) splits its list: `HasElementSplitSignal` = first token starts a line ∨ `IsMultiLineAfterChainLayout(element)` ∨ (attribute lists inside ∧ `IsMultiLineAfterLaterJoins(element)`) | The visited element's `Span` (leading and trailing trivia excluded), as written and after a run of the real `ChainLineBreakRewriter` on it | FMT-BREAK-013 on the next pass, which is the same predicate on the output. The later rewriters of the pass that change lines inside an element are `AttributeTargetFormattingRewriter` (handled by the third disjunct), `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`, `TernaryLineBreakRewriter(false)`, and `ArrayInitializerBraceLineBreakRewriter` | Agrees. Binary operators only move a line break across their operator. A pattern chain opens lines only when a delimited pattern spans lines, and an earlier rewriter already lays that pattern out over lines (fixtures `p1`, `p2`: property, positional, list, and parenthesized patterns, a `not` wrapper, every one stable). The second ternary run and the array-initializer braces judge on the lines after the chain, as the list now does (`p3`: conditional, lambda block, anonymous method, object, anonymous, collection, `with`, switch, and array initializers, tuples, interpolations, binary operands, all stable, LF and CRLF). Every FMT-BREAK-012 list kind and every gap goes through this single call path (`EnsureSeparatorsHaveEndOfLine`) | Holds |
| An index list may be joined (FMT-BREAK-014): `CanSafelyCollapseInteriorList(…, IsMultiLineAfterLaterJoins)` | The written element and the visited element, after attribute formatting and after the chain layout | The same judgment on the next pass | Agrees: `e[e.⏎B,⏎y]`, `e?[…]`, `e[e⏎.B,⏎y]`, `new E { [e.⏎B,⏎y] = 1 }`, and `e[e.F.⏎B,⏎y]` are one line in one pass and stable. `main` needed two passes for `e[e.F.⏎B,⏎y]` (fixture `p5`) | Holds |
| An indexer parameter list may be joined (FMT-BREAK-058) | As before. The old body is now `IsMultiLine(x) ∧ IsMultiLine(chain(x))`, which equals the old `IsMultiLine(chain(x))` because the chain layout writes no line break into a chain without one (`FluentChain.IsWrapped`) | — | Unchanged | Holds |
| `IsMultiLineAfterChainLayout`'s short-cut "an element written on one line stays on one line" | The element's `Span` | `ChainLineBreakRewriter.GetWrappedLayoutLineBreaks`: no line break unless `chain.IsWrapped`, which needs a line break in front of or inside a link operator. `EnsureLineBreak`'s comment-tail edit needs a line break in the gap | Agrees | Holds |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Does a list element span lines once the line-break phase's later rewriters ran | `rg -n "IsMultiLineAfter\|HasElementSplitSignal\|_chainFormatter\|new ChainLineBreakRewriter" src`: `LineBreakListRewriter.IsMultiLineAfterChainLayout` (the only `_chainFormatter.Visit`), `IsMultiLineAfterLaterJoins`, `IsMultiLineAfterAttributeFormatting` (angle-bracket lists only, whose elements are types and hold no member access), and their combination in `HasElementSplitSignal`. The pipeline's own `ChainLineBreakRewriter` is at `LineBreakPhase.cs:57`, and it is the component whose result is read (FC-044: read, not modelled) | One owner for the chain judgment, as decision 8 asked. The three-way split that remains (attribute join, FMT-BREAK-027) is the lead's recorded follow-up candidate |
| Layout of a wrapped argument or parameter list (FMT-BREAK-012) | Formatter (`LineBreakListRewriter`); RH5101, RH5102, RH5111, RH5305, RH5308, RH3202 fixes delegate to `ReihitsuFormatter`; RH5109's fix builds the layout itself (`RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider`, only `ReihitsuFormatterHelpers.DetectEndOfLine`) | Two owners; see finding 1 |
| Index-list join (FMT-BREAK-014) | Formatter; RH5307 analyzer and fix (the "same interior-scoped guard" remark at `CanSafelyCollapseBracketedArguments`). RH5307-001 does not report a list with an argument that spans lines, so the split inputs are not reported; the formatter's one-pass output `e[e.B, y]` is not flagged. On `main` the first pass left `e[e.B,⏎y]`, which RH5307 reports (FC-013), and the change removes that | No new divergence |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `MemberAccessInsideListElementTests` (51 tests: spec examples, change example, gaps, owners, positions, trivia, other side) | The exact output of FMT-BREAK-061 / FMT-BREAK-014 for each input | Any output other than the expected text under LF or CRLF; a second pass that changes the output; a phase that changes it when run alone | `AssertRuleResult`: exact text, LF and CRLF, second pass equals expected, `PhaseStabilityCheck` | Adequate. Index lists are pinned on the first pass, which is the FMT-PIPE-004 failure on `main`. The other-side cells pin both sides of the remaining-line-break boundary (FC-003), including a later link the author wrapped, a later call the layout wraps, a comma that starts a line, `// c` behind the comma, `/* c */` behind the comma, a comment/`/** */`/`#pragma`/disabled text in front of the first link |
| `LineBreakRequirementTests.CollectionWrappedOnlyBehindTheDotOfAnInvokedMemberKeepsOneElementPerLine`, `ArrayInitializerWrappedOnlyInFrontOfAnAssignmentOperatorStaysOnOneLine` | See #2061 | — | `AssertRuleResult` | Adequate |
| Five code-fix tests (RH5101, RH5111, RH5308, RH5305, RH3202), `[DataRow("\n")]`, `[DataRow("\r\n")]` | The fix result is the formatter's one-line list | A wrapped list, a missing diagnostic, a different line ending | `VerifyCodeFixWithEndOfLine`: diagnostics from markup, the fix through the verifier with re-analysis, and an exact-text comparison of one application with line endings | Adequate. Each class keeps its `GetFixAllScenario` |

### Failure classes dismissed

- FC-001, FC-002, FC-003: traced; see *Guard scope*. The "remaining line break" boundary is pinned on both sides.
- FC-004, FC-005, FC-019, FC-020, FC-021 (*Trivia in a gap*): the change removes no token and joins no gap itself. The list decision now leaves separators alone where before it wrote a line break behind them. A gap behind a dot or inside a link operator cannot hold trivia (FMT-UNSUP-015, FMT-UNSUP-016). A gap in front of the first link with a comment, a directive, or disabled text blocks the chain join (`IsFirstLinkBlocked`), and the judgment then sees the element as multi-line, because it reads the chain layout's own result. Tests cover `/* */`, `/** */`, `// c`, `#pragma`, and `#if FALSE` in each position named above.
- FC-006, FC-022 to FC-026, FC-029, FC-036: no token is added, renamed, or reordered, and no literal or key/value layout is touched.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code fix changed. Results change by delegation and converge in one iteration (tests; `apply-fix.sh` for RH5102 `M(e⏎.B, y, y)`).
- FC-010, FC-011, FC-012: no loop. Two passes and per-phase stability are checked by `AssertRuleResult`, and every audit fixture was stable on the second pass, LF and CRLF.
- FC-013, FC-014: no formatter output is flagged. RH5101, RH5102, RH5109, and RH5307 report none of the new one-line outputs, and RH5307's flag on `main`'s first-pass `e[e.B,⏎y]` goes away. The fix/formatter divergence is finding 1, not FC-013.
- FC-027 (*Parents of the handled node*): positions traced (`p3`, `p4`): lambda expression and block bodies, anonymous method, object/anonymous/collection/array initializers, `with`, switch expression, tuple, interpolation, binary operands, `ref`, `nameof`, nested calls, conditionals, patterns. Each is either one line, or multi-line through a construct that lays out its own lines before the list rewriter, and stable.
- FC-028: the code fixes reach the formatter through `FormatNodeInDocument(WithContext)Async`, and the RH5101, RH5111, RH5308, RH5305, and RH3202 tests pin it. Detached `FormatNode` is called by RH5401 and RH5419 only, and they do not reach this shape (05-test-implementer).
- FC-031, FC-037: summaries of `_chainFormatter`, `IsMultiLineAfterChainLayout`, `IsMultiLineAfterLaterJoins`, and `HasElementSplitSignal` describe the new code. The `CanSafelyCollapseInteriorList` and `EnsureSeparatorsHaveEndOfLine` summaries remain true. No comment-only change needs proof.
- FC-032: the cleaner's Release build and test results are on the same production code (87fa1aa → 941b03a changed only handovers).
- FC-033, FC-034, FC-035: tests use the issue's own inputs, and the expected values come from the spec and from `main`'s unchanged lines, not from the patched code (05-test-implementer). The issue input `M(e⏎?.B, y)` is tested as `M(e⏎?.B ?? 0, y)`, the compiling form.
- FC-038 to FC-043: no shape is declared, and the precheck is unchanged.
- FC-040: the judgment runs the chain layout itself, so whichever trivia kind the parser produces for a `///` or `/** */` comment, the list follows the chain's own decision.
- FC-044: the guard reads the result of the real `ChainLineBreakRewriter`; it models nothing.
- *Picking the last element*, *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Tab width*: no element picked by position, no token removed, no declaration moved, no `SyntaxFactory` node built, no column computed.
- Performance (check 7): `IsMultiLineAfterChainLayout` visits only multi-line elements of lists with two or more elements. `--check` over the 2191 C# files of `origin/main`'s `src/` and `tests/` took 19.9 s / 21.2 s (`main`) and 21.0 s / 20.3 s (branch), so no measurable cost. The branch formatter also reports 0 files needing formatting there.

### Architecture findings

Finding 1. Components: `LineBreakListRewriter` (FMT-BREAK-012, FMT-BREAK-061) and `RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider` (RH5109-003). The decision they share is the layout of a parameter list that its author wrapped. The structural cause is one rule implemented in two places: the RH5109 fix writes the one-parameter-per-line layout itself instead of delegating it to the formatter, as RH5102-003 does for argument lists. Input: `void P(int a = K⏎.V, int b = 0, int c = 0)` gives one line through the CLI and one parameter per line through the fix. The same cause already shows on `main` for `void P(int a⏎= 1, int b = 0, int c = 0)` (FMT-BREAK-047). This run extends it to the member-access joins. Visible output: changing RH5109's fix results is an output question.

### Hints

- `IsMultiLineAfterLaterJoins`'s summary names the indexer parameter lists and the index lists as its users. `HasElementSplitSignal` also calls it for an element with attribute lists. The summary is incomplete, but not wrong.

### Follow-up candidates

- RH5102-003's descriptive clause ("which puts every argument on its own line") is already inaccurate on `main` for `M(x⏎+= 1, y, y)`, whose fix result is one line (FMT-BREAK-047). It belongs to finding 1 if the lead routes that one; otherwise it is a text follow-up.
- The candidates already in `00-lead.md` (the FMT-BREAK-027 attribute join; one owner for the element judgment and one statement of "judged once … joined" in the spec) stand. I found nothing that changes them.

## thoenissen/Reihitsu#2061

### Scope

Same head, base, and state as above. No production change for this issue. The maintainer's answer B is stated in FMT-BREAK-022 on `main`.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Guard scope

_N/A — no predicate changed for this issue._ The collection-expression judgment stays on the lines as written (FMT-BREAK-022). `M([e.⏎B, y], y)` and `int[] c = [e.⏎B,⏎y]` keep one element per line, and both are stable (`p5`, FMT-BREAK-061's third example test).

### Policy ownership

_N/A — no policy changed for this issue._

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `LineBreakRequirementTests.CollectionWrappedOnlyBehindTheDotOfAnInvokedMemberKeepsOneElementPerLine` (`int[] d = [x.⏎GetHashCode(), y]`) | Answer B: one element per line | A one-line collection; instability; a phase that changes it | `AssertRuleResult` | Adequate |
| `LineBreakRequirementTests.ArrayInitializerWrappedOnlyInFrontOfAnAssignmentOperatorStaysOnOneLine` (`new[] { x⏎+= 1, y }`) | FMT-BREAK-046: the array initializer is judged after the join | Braces on their own lines | `AssertRuleResult` | Adequate |

The issue's other four inputs are pinned, all through `AssertRuleResult`: `[x⏎+= 1, y]` and `[Ov(out⏎var z), y]` by `LineBreakRequirementTests.SpecExampleCollectionWrappedOnlyAtAJoinedGapKeepsOneElementPerLine`; `[new⏎D(), null]` by `LineBreakRequirementTests.CollectionWrappedOnlyAtFurtherJoinedGapsKeepsOneElementPerLine`; `M([x⏎+= 1, y], y)` by `AssignmentInsideArgumentListTests.SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine`. I checked each with `rg -U`. The issue writes `[Id(out⏎var z), y]` and `[new⏎E(), y]`; the pinned cells differ only in the called method and the type name, so the shape is the same (FC-034 dismissed).

### Failure classes dismissed

Every class: there is no production change, and the two new tests pin today's output, which answer B and FMT-BREAK-046 demand. FC-017 is adequate (above).

### Architecture findings

_None._

### Hints

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Check 8: no `TODO`, no commented-out code, and no tracker number in the changed source or tests.
- Check 9: no edit outside the run's scope.
- Check 10: every changed expected value is demanded by answers 1A/2A (`00-lead.md`, change doc *Decisions*) or by unchanged requirements (FMT-BREAK-013, FMT-BREAK-014, FMT-PIPE-004, FMT-BREAK-022, FMT-BREAK-046; decisions 4–6). Finding 2's output is covered by 2A through FMT-BREAK-012 but is not listed in the change doc.
- Check 11: no special case. The change is a general judgment that reads the chain layout's result.
- No test was re-run. The roles' results stand, and no finding turns on a test.
