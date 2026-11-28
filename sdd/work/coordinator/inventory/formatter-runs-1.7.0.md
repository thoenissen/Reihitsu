# Formatter runs of 1.7.0: dependency inventory

Prepared 2026-11-28 on `coordinator` (= origin/main 6bb4a8ada + `sdd/work/coordinator/`). Issue bodies and all comments read through the REST API. Premises checked by running the CLI built from this tree (copy in a scratch directory, `reihitsu-format` over probe files holding each issue's input) and by reading the code. No open pull requests on `main`.

Gates from the roadmap:
- #953 (continuation indent, FMT-INDENT-034) is closed; it shipped with PR #1920 (merged 2026-11-22).
- #1935 is closed; it shipped with PR #1946 (merged 2026-11-25). `BraceBlankLinePolicy.IsClosingTokenOfPatternOrCollectionExpression` already lists `PositionalPatternClauseSyntax`.
- Milestone 1.6.0 has no open issues, so its indentation runs are done. #1937 is unblocked.

## Shared files that every run touches

- `sdd/specs/formatter/line-breaks.md`: every run below edits it. Each run edits different requirements, so treat it as soft-shared (a rebase, not a blocker). If the coordinator applies "a shared file blocks" strictly, every formatter run serializes.
- `sdd/specs/requirement-ids.txt` is the ID ledger (latest IDs: FMT-BREAK-046, FMT-STRUCT-030, FMT-UNSUP-023). Every behavior run that adds a requirement takes the next free number, so two behavior runs open at once collide on the number. The refactor runs (R1a–R1c) add no IDs. **Rule: at most one behavior run (J, AC, E, L) open at a time, or the coordinator reserves the ID numbers per run up front.**
- Registries: none of these runs adds a rule, so no `*.resx`, `Resources.Designer.cs`, `Debug.ruleset`, `Release.ruleset`, or package `README.MD` changes. Precheck reasons are constants in `PrecheckPhase.cs`, not resources.
- `sdd/changes/2026-11|12/` gets a new change doc per behavior run (new files, no conflict).

## Proposed regrouping

The planned one-owner run (#1517 #1519 #1654 #862 #1937 #1989) covers three unrelated owner sets and about 20 production files. Split it into three disjoint runs:

| Run | Issues | Kind |
|---|---|---|
| R1a join-gap owners | #1654 #1989 | refactor, no output change |
| R1b accessor-list owner | #1519 #862 | refactor, no output change |
| R1c delimited-list owner and line-break whitespace | #1937 #1517 | refactor, no output change |
| J unowned joins (one OQ round) | #1639 #1646 #1648 #1927 #1875 #1876 #1905 #955 | behavior (OQ) |
| AC accessor lists and accessor arrows (one OQ round) | #1829 #1830 #1863, #1442 item 15; close #1653 | behavior (OQ) |
| E extension blocks | #1636 #1785 #1446 #1959 #1960; #1845 as an OQ only | behavior (OQ; #1959 and #1960 decided) |
| L lists, switch arms, patterns | #956 #1889, #1442 items 17 and 18 | behavior (OQ) |
| Close | #1645 (shipped), #1652 (today = A), #1653 (today = A) | — |

## Premise check per issue (observed on the current tree)

| Issue | Today's output | Verdict |
|---|---|---|
| #1517 | `TokenGapNormalizer` (line 224), `LineBreakTriviaUtilities` (line 227), and `LineBreakInitializerRewriter.CleanupTrailingWhitespaceBeforeToken` (10 call sites) still trim; `TernaryLineBreakRewriter` (156, 194) and `ChainLineBreakRewriter` (200) also do | valid; the reach is wider than the issue states |
| #1519 | accessor-list braces placed in `LineBreakBlockRewriter.VisitAccessorList` and in `DeclarationBraceLineBreakRewriter` (indexer → `AccessorListLayout.Apply`) / `PropertyLayoutLineBreakRewriter` | valid |
| #1654 | `LineBreakAssignmentRewriter` + `ListElementInteriorJoinRewriter.IsOwnedGap` | valid |
| #862 | copies in RH5047, RH5408 analyzer, **RH5408 code fix (line 87)**, `LineBreakDetection`, `AttributeTargetUtilities`; similar test in `Core/ConditionalGroupUnitUtilities.cs:42` | valid; five or six copies, not four |
| #1937 | three contributors + three `LineBreakInitializerRewriter` methods; closing-delimiter list complete | valid, unblocked |
| #1989 | `ListElementInteriorJoinRewriter.IsOwnedGap` does not consult `JoinedGapUtilities` | valid (maintainer comment widens the scope to every FMT-BREAK-041 gap in a list element) |
| #1639 | `where⏎T` → `T : …` one level deeper than `where` (= option B) | open; the issue's Before is outdated, today = B |
| #1645 | `X⏎= 1` → `X = 1` (FMT-BREAK-016, `JoinedGapUtilities.GetEqualsGap`, continuation-join change doc) | **shipped by #1920; close** |
| #1646 | `using Alias⏎    = System.String;` kept with continuation indent (= option B) | open; Before outdated, today = B |
| #1648 | `()⏎=>⏎1` → `()⏎    => 1;`: the gap behind `=>` is joined (FMT-BREAK-041); the gap in front is not | narrowed to the gap in front of a lambda's `=>` |
| #1652 | `M(x⏎+= 1, y)` → `M(x += 1, y);` | **today = option A; close with a characterization test** (Refs) |
| #1653 | `int this⏎[int a] { get; }` → `int this[int a] { get; }` | **today = option A; close with a characterization test** (Refs) |
| #1829 | the break is kept on every declaration (continuation indent) = option A, recommended | A = no code change; only a spec statement (non-goal) |
| #1830 | still expands to four lines | valid |
| #1927 | all six gaps kept as continuation lines (= option B) | valid |
| #1636 | `where` stays on the `extension<T>(…)` line; `GetConstraintClauseAdapter` has no extension block | valid |
| #1785 | `extension(int value) {` … `} }` kept; `DeclarationBraceLineBreakRewriter.IsBracedTypeDeclaration` has no extension block | valid |
| #1446 | RH5404 compares only the brace lines (open == close); the formatter part is #1785 | valid; its formatter half duplicates #1785 |
| #1845 | analyzer only; no formatter file | OQ only (recommended B = no change); with A, an analyzer run of its own |
| #1959 | early return at `RH5404ElementMustNotBeOnSingleLineAnalyzer.cs:52-56` | valid; decided A, the fix output follows #1960 |
| #1960 | `}⏎;` → `}⏎    ;`; `class H {…};` kept; the comment case gets indented | valid; decided C (remove) / A (guard) |
| #956 | arms stay on one line (`1 => 2, _ => 3`); `N(a, b⏎)` keeps `)` on its own line | valid (both remaining parts) |
| #955 | `C(string s) :⏎this(1)` → `:` alone, `this(1)` one level deeper | part 1 valid; part 2 already done (FMT-BREAK-037) |
| #1442 | item 15: `int Q /* q */ { get; set; }` still expanded, but `public⏎int B { get; }` is now joined by the modifier join (FMT-BREAK-041) and keeps `{ get; }`; item 17: `a ? (b ? 1 : 2) : 3` stays on one line; item 18: `case (1 or⏎2):` → `case⏎(⏎1⏎or 2⏎):` | items 15 (comment half), 17, and 18 open; 15's second input is shipped |
| #1863 | `get⏎=> _v;` kept with continuation indent (= option B) | open; Before outdated, today = B |
| #1875 | `i⏎++;` kept; `Baz(i⏎++, 2)` splits the argument list | valid |
| #1876 | `new⏎[]` already joined (FMT-BREAK-041 KeywordOperand); `new int⏎[3]` and `stackalloc⏎[]` kept | narrowed to the rank specifier and `stackalloc` |
| #1889 | wrapped parameter list of an expression-bodied indexer kept | valid |
| #1905 | qualified-name continuation now at the FMT-INDENT-034 column (= option B for a plain break) | valid; option A is a join |

The output questions of #1639, #1646, #1863, #1905, and #1927 need a new Before: since FMT-INDENT-034, today's output is the issue's option B.

## Runs

### R1a — join-gap owners (#1654, #1989)

- Premise: valid (above).
- Production: `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` (both issues), `.../Rewriter/LineBreakAssignmentRewriter.cs` (#1654), `.../Rewriter/ContinuationJoinRewriter.cs`, `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` (#1989).
- Specs: `sdd/specs/formatter/line-breaks.md` (FMT-BREAK-011, -015, -016, -041).
- Tests: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ListElementInteriorJoinTests.cs`, `ContinuationJoinTests.cs`, `EnumMemberValueLayoutTests.cs`/parameter-default tests (a new multi-line literal default case).
- Predecessors: none. Start now.

### R1b — accessor-list owner (#1519, #862)

- Premise: valid; #862 has five or six copies (the RH5408 code fix and possibly `ConditionalGroupUnitUtilities` as well).
- Production: `.../LineBreaks/Rewriter/LineBreakBlockRewriter.cs` (`VisitAccessorList`), `.../Rewriter/DeclarationBraceLineBreakRewriter.cs` (indexer branch), `.../Rewriter/PropertyLayoutLineBreakRewriter.cs`, `.../LineBreaks/Utilities/AccessorListLayout.cs`, `.../Utilities/LineBreakDetection.cs`, possibly `BracePlacer.cs`; `src/Reihitsu.Core/AttributeTargetUtilities.cs` + a new or extended Core helper (#862); `src/Reihitsu.Analyzer/Rules/Layout/RH5047…Analyzer.cs`, `RH5408…Analyzer.cs`, `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5408…CodeFixProvider.cs`.
- Specs: `line-breaks.md` (FMT-BREAK-002, -024 ownership wording); none for #862 (no behavior).
- Tests: `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeBraceTests.cs` (accessor-list target, node level), `Regression/LineBreaks/AccessorList*Tests.cs`, `Unit/LineBreaks/LineBreakDetectionTests.cs`, `PropertyLayoutLineBreakRewriterTests.cs`; `tests/Reihitsu.Core.Test` (new helper); the RH5047/RH5408 tests stay unchanged.
- Predecessors: none. Start now.
- Two packages (formatter + Core + analyzer) in one run is fine: #862 is a pure refactor.

### R1c — delimited-list owner and line-break whitespace (#1937, #1517)

- Why together: #1517 removes `CleanupTrailingWhitespaceBeforeToken` from exactly the three `LineBreakInitializerRewriter` methods (`VisitCollectionExpression`, `VisitListPattern`, `LayOutPositionalClause`) that #1937 merges. Separate runs would conflict in that file.
- Production: `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs`, `.../LineBreaks/Utilities/TokenGapNormalizer.cs`, `.../Utilities/LineBreakTriviaUtilities.cs` (possibly `TernaryLineBreakRewriter.cs`, `ChainLineBreakRewriter.cs`, `ArrayInitializerBraceLineBreakRewriter.cs` if #1517 takes its full reach), `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/CollectionExpressionContributor.cs`, `ListPatternContributor.cs`, `RecursivePatternContributor.cs`, `CommentIndentationContributor.cs`, `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BraceBlankLinePolicy.cs`.
- Specs: `line-breaks.md` (FMT-BREAK-022, -029), `cleanup.md` (FMT-CLEAN-001), `indentation.md` (FMT-INDENT-025, wording only).
- Tests: `Unit/LineBreaks/TokenGapNormalizerTests.cs`, `LineBreakResidueWhitespaceTests.cs`, `Unit/Indentation/Contributors/*`, `Regression/LineBreaks/PositionalPatternLayoutTests.cs` (unchanged expectations).
- Predecessors: none (#1935 and 1.6.0 indentation runs merged). Start now.
- Keep #1517 out of `TernaryLineBreakRewriter`, or sequence L (#1442 item 17) after R1c.

### J — unowned joins, one OQ round (#1639 #1646 #1648 #1927 #1875 #1876 #1905, plus #955 part 1)

- Common cause: a gap no line-break requirement owns; the established scheme is the FMT-BREAK-041 joins (`JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`) with FMT-UNSUP-017 refusing a comment or directive in the gap, or the FMT-BREAK-040 attached-part join. #1645 is removed (shipped); #1652 and #1653 are closed (today = A); #1829/#1830 go to AC; #1863 goes to AC (its owner is `PropertyLayoutLineBreakRewriter`, FMT-BREAK-026). #955 part 1 (a wrap behind a constructor initializer's `:`) is the same kind of join and joins J; it could stay in L instead.
- Production: `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs`, `.../Core/Utilities/JoinedGapUtilities.cs`, `.../LineBreaks/Rewriter/ContinuationJoinRewriter.cs`, `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` (new reasons) for #1646 (using-alias `=`, `GetEqualsGap`), #1648 (in front of a lambda's `=>`), #1927 (`in` in front, query `in`/`equals`, relational pattern, prefix unary, `return⏎;`), #1905 (qualified name behind `.`); `.../Rewriter/GenericConstraintLineBreakRewriter.cs` for #1639 (FMT-BREAK-037's owner) **or** a JoinedGap kind (decide in the run); `src/Reihitsu.Core/AttachedPartGapUtilities.cs`, `.../Rewriter/AttachedPartLineStartRewriter.cs`, `ListElementInteriorJoinRewriter.cs` for #1875/#1876 (FMT-BREAK-040); `.../Rewriter/DeclarationBraceLineBreakRewriter.cs` (`EnsureConstructorInitializerOnNewLine`) and `Indentation/Contributors/ConstructorInitializerContributor.cs` for #955.
- Logical link to the analyzers: `Reihitsu.Core/AttachedPartGapUtilities` is also used by RH5115, RH5116, and `AttachedPartLineBreakCodeFixProviderBase`. Widening it for `++`/`[3]` would widen those rules (P11: it must not). Use a formatter-side predicate or keep the analyzer reach unchanged.
- Specs: `line-breaks.md` (FMT-BREAK-010, -015, -037, -040, -041; non-goals), `unsupported-syntax.md` (FMT-UNSUP-014, -017 lists), `using-directives.md` (#1646 must agree), `indentation.md` if FMT-INDENT-034's list shrinks; new IDs in `requirement-ids.txt`; a change doc.
- Tests: `Regression/LineBreaks/ContinuationJoinTests.cs`, `AttachedPartLineStartTests.cs`, `ConstraintClauseLineBreakTests.cs`, `Unit/Precheck/UnsupportedJoinedGapCommentTests.cs`, `UsingDirectives` tests, new regression tests with idempotency; `tests/Reihitsu.Analyzer.Test/Formatter/**` code-fix formatter tests whose output contains these gaps.
- Predecessors: **R1a** (shared `JoinedGapUtilities.cs`, `ContinuationJoinRewriter.cs`, `ListElementInteriorJoinRewriter.cs`). With #955: also **R1b** (shared `DeclarationBraceLineBreakRewriter.cs`). Conflicts with E through `GenericConstraintLineBreakRewriter.cs` (#1639 vs #1636) and `DeclarationBraceLineBreakRewriter.cs` (#955 vs #1785). Serialize J and E.
- Size: eight issues but one family. If one PR is too large, do one OQ round and two PRs in a row: J1 FMT-BREAK-041 gaps (#1646 #1648 #1927 #1905 #1639), J2 attached parts (#1875 #1876) + #955. Both parts share `PrecheckPhase.cs`, so they cannot run in parallel.

### AC — accessor lists and accessor arrows, one OQ round (#1829 #1830 #1863, #1442 item 15; close #1653)

- Common cause: FMT-BREAK-024/-026 for accessor lists of a declaration whose head is wrapped or holds a comment. #1830 depends on #1829's answer (maintainer comment); #1442 item 15 ("an accessor list that cannot be joined is left as written") is the same decision as #1830; #1863 is the accessor variant of FMT-BREAK-026.
- Production: `.../LineBreaks/Utilities/AccessorListLayout.cs`, `.../Rewriter/PropertyLayoutLineBreakRewriter.cs` (`CollapseExpressionBody`), `.../Utilities/LineBreakDetection.cs`; possibly `JoinedGapUtilities.cs`/`PrecheckPhase.cs` if #1863 is built as a join with a refusal (then it conflicts with J).
- Specs: `line-breaks.md` (FMT-BREAK-018, -024, -026; #1829 as a stated non-goal with A); a change doc; IDs if any.
- Tests: `Regression/LineBreaks/AutoAccessorListLayoutTests.cs`, `AccessorListAccessorLineBreakTests.cs`, `IndexerParameterListLayoutTests.cs` (#1653 characterization), `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5408…FormatterTests.cs` (RH5408 fix goes through the formatter).
- Predecessors: **R1b** (shared `AccessorListLayout.cs`, `PropertyLayoutLineBreakRewriter.cs`, `LineBreakDetection.cs`).

### E — extension blocks (#1636 #1785 #1446 #1959 #1960; #1845 OQ)

- Premise: all valid; #1446's formatter half equals #1785; #1959 and #1960 are decided (comments, binding).
- Production: `.../Rewriter/GenericConstraintLineBreakRewriter.cs` (`GetConstraintClauseAdapter`), `.../Rewriter/DeclarationBraceLineBreakRewriter.cs` (`IsBracedTypeDeclaration`), `.../Rewriter/MemberLineStartRewriter.cs` (already names extension blocks; check it), blank-line policy for members, `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/EmptyTypeDeclarationSemicolonTransform.cs` or a new transform + `StructuralTransformPhase.cs` (`CreateRewriters`) for #1960, `IndentationPhase`/`LayoutComputer` for the kept `;` column; analyzers `src/Reihitsu.Analyzer/Rules/Layout/RH5110…Analyzer.cs`, `RH5404…Analyzer.cs`, code fixes `RH5110…CodeFixProvider.cs` and `RH5404…CodeFixProvider.cs` (both delegate to `ReihitsuFormatter`).
- Specs: `line-breaks.md` (FMT-BREAK-002, -007, -023), `indentation.md` (FMT-INDENT-017, the base-list kind paragraph), `structural-transforms.md` (new FMT-STRUCT-031), `blank-lines.md` (FMT-BLANK-011 for #1960 Q2), `sdd/specs/analyzer/RH5110.md`, `RH5404.md`, `RH3202.md` (the kind list, per #1785); rule pages `documentation/rules/RH5110.md`, `RH5404.md` only where the report description names kinds; `requirement-ids.txt`; a change doc.
- Tests: `Regression/LineBreaks/ConstraintClauseLineBreakTests.cs`, `UnionDeclarationLayoutTests.cs` (sibling pattern), new extension-block regression tests, `Unit/StructuralTransforms/*`; `tests/Reihitsu.Analyzer.Test/Formatting/RH5110…Tests.cs`, `RH5404…Tests.cs`, `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5110…FormatterTests.cs`, `RH5404…FormatterTests.cs` (LF and CRLF).
- Logical links (in the run): the RH5110 fix follows #1636's formatter change; the RH5404 fix for extension blocks follows #1785; the #1959 fix output follows #1960 (no trailing `;`).
- #1845 shares no file with the formatter work. Ask its OQ in E's round; with B (recommended) it closes with a spec note; with A it becomes an analyzer run of its own (RH7102–RH7106, RH7109, RH7110 analyzers, their specs, and rule pages).
- Predecessors: **R1b** (shared `DeclarationBraceLineBreakRewriter.cs`, whose indexer branch #1519 changes). Conflicts with J (see J).

### L — lists, switch arms, patterns (#956, #1889, #1442 items 17 and 18)

- #956 remaining parts: one switch-expression arm per line (plus the comma between arms), and a `)` on its own line in an argument list (or RH5102 stops reporting it). #1889: join an expression-bodied indexer's wrapped parameter list (removes a SHARED-DIAG-010 exception). #1442 item 17 (a parenthesized nested conditional) and item 18 (`case (`) are list and pattern layouts. Both parts of #956 may be two PRs (the issue allows it).
- Production: `.../Rewriter/LineBreakBlockRewriter.cs` (`VisitSwitchExpression`), `Indentation/Contributors/SwitchExpressionContributor.cs`, `.../Rewriter/LineBreakListRewriter.cs` (argument-list `)`, indexer parameter list), `.../Rewriter/TernaryLineBreakRewriter.cs` (item 17), `.../Rewriter/LineBreakInitializerRewriter.cs` (`VisitParenthesizedPattern`) + `.../Utilities/PatternLineStartUtilities.cs` (item 18); possibly `RH5102…Analyzer.cs`/`CodeFixProvider.cs` if the `)` answer is "keep and stop reporting".
- Specs: `line-breaks.md` (FMT-BREAK-008, -011, -012, -022, -024, -025, non-goals), `switch-case-braces.md`/FMT-SWITCH-004, `indentation.md` (FMT-INDENT-026), `sdd/specs/analyzer/RH5102.md`, `RH5419.md`, `RH5206.md` (the -003 example), `sdd/specs/shared/diagnostics.md` (SHARED-DIAG-010); `requirement-ids.txt`; a change doc.
- Tests: `Regression/LineBreaks/ArgumentListLineStartTests.cs`, `IndexerParameterListLayoutTests.cs`, `PatternChainLayoutTests.cs`, `CaseWhenClauseLayoutTests.cs`, switch-expression tests; `tests/Reihitsu.Analyzer.Test/Formatting/RH5419…Tests.cs` (`VerifyFormatterKeepsAReportedParameterListOnSeveralLines` flips), `RH5102…Tests.cs`, `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5102…FormatterTests.cs`.
- Predecessors: **R1b** (`LineBreakBlockRewriter.cs`), **R1c** (`LineBreakInitializerRewriter.cs`; `TernaryLineBreakRewriter.cs` if #1517 reaches it). Outside this set: #956 before #1739 (1.10.0).

## Graph

```
R1a ──► J ──┐
R1b ──► AC   ├─ (J, AC, E, L: one at a time — requirement-ids.txt, line-breaks.md; J↔E also share production files)
R1b ──► E ──┘
R1b, R1c ──► L
```

Proposed start-now set: **R1a, R1b, R1c** (disjoint production files; only `line-breaks.md` is shared, in different requirements). Closes to file first: #1645, #1652, #1653 (the last two as `Refs` characterization tests, or closed by the maintainer directly).

Proposed behavior order after the refactors: E (two of its questions are already decided, and 1.10.0 depends on #1636/#1785) → J (largest OQ round) → AC → L; AC or L may go before J if the OQ answers arrive first, as long as one behavior run is open at a time.

1.8.0 code-fix layout runs need J, AC, E, and L merged ("formatter output of 1.6.0/1.7.0 settled").
