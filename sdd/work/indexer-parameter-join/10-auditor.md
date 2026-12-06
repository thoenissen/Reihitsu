Role: auditor
Commit: 4c1894c2b1bb779b8131f7f55d188e9c218f1e42
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from the issues (read with `gh api`), `00-lead.md`, handovers `01` to `09`, the accepted change doc `sdd/changes/2026-12/indexer-parameter-list-join.md`, the specs it changes, and the diff. Fixtures were under `/tmp/aud10/`, outside the repository.

Every finding below is confined to spec text, change-doc text, or one XML summary, so none can reach compiled behavior, diagnostics, or rule metadata. The reason is given per finding. The code, tests, and probes found no defect.

## thoenissen/Reihitsu#1889

### Scope

- Head `4c1894c2b1bb779b8131f7f55d188e9c218f1e42`, the checked-out commit.
- Base `origin/main` is `6e1f798ac2a5beb4b02d33133c021eb04e15843e`. I confirmed it with `git ls-remote` and `git merge-base --is-ancestor`: it is merged.
- Full audit of `git diff 6e1f798…HEAD`. Production code is one file, `LineBreakListRewriter.cs`. The rest is the tests, specs, and change doc that the handovers describe. No state mismatch.

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `sdd/specs/formatter/line-breaks.md`: FMT-BREAK-058 statement (line 1380), FMT-BREAK-012 statement and its section (lines 951, 1160–1263); change doc *What*, first sentence | FC-002 | – | PR-introduced | **The statement contradicts its own examples.** FMT-BREAK-058 applies to a list "multi-line as FMT-BREAK-012 counts it — two of its parameters start on different lines", and the change doc's *What* says the same.<br><br>**Counterexample.** In three of the four joined lists of the one-pass example, every parameter starts on the first line: `int this[byte a, byte b = byte⏎.MaxValue]`, `int this[sbyte a, [A]⏎[B]⏎int b]`, `int this[decimal a, int b = 1, int c = int⏎.MaxValue]`. The statement does not reach these lists. FMT-BREAK-012, which then governs them, judges the spanning parameter after FMT-BREAK-015/016 alone and splits them one per line. That is the two-pass result the skeptic's class A ruled out. The code, the tests, and answer 3A join them.<br><br>**Misplaced examples.** That example, and the extension-block/partial example, sit under the FMT-BREAK-012 heading (lines 1160 and 1226), not under FMT-BREAK-058. Under FMT-BREAK-012, the one-pass example contradicts FMT-BREAK-012's own spanning sentence and its "where FMT-BREAK-058 does not join it". `04-spec-author.md` says these examples belong to FMT-BREAK-058.<br><br>**Why text only.** The code, the tests (tagged FMT-BREAK-058), and the examples agree. Only the normative wording and the place of two examples are wrong. | Move both examples under FMT-BREAK-058. State its trigger as the code decides it: the list spans lines between its brackets, so two parameters start on different lines or a parameter spans lines as written. Drop the narrowing gloss in FMT-BREAK-058 and in the change doc's *What*. |
| 2 | medium | `sdd/specs/shared/diagnostics.md` SHARED-DIAG-010: statement ("where only a parameter that spans lines keeps it there, the fix is offered and joins the list, the parameter included") and `Why` (last sentence). Same claim restated in FMT-BREAK-058 `Why`, in RH5419-003 `Why`, and in the change doc *The guard covers the whole list* and *RH5419 keeps reporting the lists the formatter keeps* | FC-002 | – | PR-introduced | **Class:** how RH5419's fix treats a list that only a spanning parameter keeps split.<br><br>**Members that fail:** a parameter that spans lines through a multi-line literal. The fix's join reaches only trivia, and RH5419-004 (unchanged) withholds the fix where "a literal inside the parameter list that spans lines" keeps the indexer over several lines.<br><br>**Counterexample.** `scripts/apply-fix.sh RH5419` on `int this[int a,⏎string s = """⏎x⏎"""] => a;` gives `no-fix-offered`, LF and CRLF. So does `string s = @"x⏎y"`. This raw-string list is FMT-BREAK-058's own first example of a list the formatter keeps split.<br><br>**Members that hold:** a wrap in trivia. `1 +⏎2`, a ternary, a tuple type, and `[A,⏎B]` are joined by the fix, as the skeptic showed (`8 fixed`).<br><br>The new SHARED-DIAG-010 sentence is normative and contradicts RH5419-004 for the failing members.<br><br>**Why text only.** RH5419's code is unchanged, and RH5419-004 states its real behavior. | Narrow each statement to a parameter whose line breaks lie in trivia. Alternatively say that the fix is offered as RH5419-003 and RH5419-004 decide, and name the multi-line literal as a case where it is withheld. |
| 3 | low | Change doc, *Visible output changes → Code fixes*: "These two fixes reformat that list today, so their results change", and "RH5408, RH5113, and RH5404 do not report the wrapped indexers that were tried" | – | – | PR-introduced | **The list of changed fix results is incomplete.** RH5404's fix formats the whole reported type through the formatter (RH5404-003, via `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`). It reports a type whose `{` shares its line with the first member (RH5404-005), and such a type can hold a wrapped indexer.<br><br>**Counterexample.** `scripts/apply-fix.sh RH5404` on `class C⏎{ int this[int a,⏎           int b] => a;⏎}` gives `{⏎    int this[int a, int b] => a;⏎}`, LF and CRLF (`2 fixed`). Before this change, the formatter, and so this fix, kept the list one parameter per line.<br><br>**Why text only.** The output is demanded by the unchanged RH5404-003 together with FMT-BREAK-058, exactly like RH5110 under answer 4A. No test in the diff asserts it. | Add RH5404 next to RH5417 and RH5110 as a fix whose result changes, and correct the "do not report" sentence. |
| 4 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs`, XML summary of `CollapseDelimitedListToSingleLine` | FC-031 | – | PR-introduced | **The summary names a list the method never collapses.** It says the method collapses "an angle-bracket list, or an indexer's bracketed parameter list (FMT-BREAK-058)". Its only callers are `VisitTypeArgumentList`, `VisitTypeParameterList`, and `VisitFunctionPointerParameterList` (lines 842, 859, 876). `VisitBracketedParameterList` calls `CanSafelyCollapseInteriorList` and `JoinDelimitedListOntoOneLine` directly (lines 814–816). The rename from `CollapseAngleBracketListToSingleLine` rests on the same false premise, as stated in `07-implementer.md`.<br><br>**Why text only.** It is an XML documentation comment, and no compiled token changes. `scripts/verify-text-only.sh` proves the repair. | Correct the summary to the angle-bracket lists. The method name may go back to the old one, or stay. |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A comment, directive, or disabled text keeps the indexer list from being joined | `SyntaxNodeUtilities.InteriorContainsCommentOrDirective(node)` on the visited list: `node.Span`, from the start of `[` to the end of `]`. That is the `[`'s trailing trivia, the trivia of every interior token, and the `]`'s leading trivia, also inside structured trivia. `JoinDelimitedListOntoOneLine` edits only gaps inside that span: `[`→first parameter, the parameters' first tokens, the separators, and the gap in front of `]`. | RH5419 fix `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`: the gaps of the tokens from `[` through `]`, the same span, checked only when `[` and `]` are on different lines. FMT-BREAK-058 second bullet: the same span. | Same span and the same boundaries, the `[`'s leading and `]`'s trailing trivia excluded on all three. The one-line case differs only where neither side joins anything. | holds. Tests cover the guard boundary on both sides (FC-001, FC-003): `this /* c */ [`, `this // c⏎[`, `#if` in front of `[`, `// c` and `/* c */` behind `]`, and `/* */` behind `[`, behind a comma, in front of `]`, and inside a parameter. They also cover `//` on its own line, `#pragma`, `#if` without disabled text, `#if false`, and `/** */` in all three documentation modes. |
| Which lists FMT-BREAK-058 joins | `LineBreakDetection.IsMultiLine(node)`: `[` and `]` on different lines | FMT-BREAK-058 statement: "two of its parameters start on different lines" | The code is broader. The extra members, and what they give: a wrap only behind `[` or in front of `]` gives the same output as the fallback. One parameter gives no gap to join. Parameters that all start on one line with one written spanning give the spec examples' joined output. | The code matches the examples, tests, and answer 3A. The statement is narrower: finding #1. |
| A parameter that spans lines keeps the list split | `IsMultiLine(written parameter) && IsMultiLineAfterLaterIndexerParameterJoins(visited parameter)`. The second runs `AttributeTargetFormattingRewriter` when an attribute list is present, then `ChainLineBreakRewriter`. Both are the real rewriters, so the code reads their result rather than copying their rules (FC-044 allows it). | FMT-BREAK-058 first bullet: "as this phase leaves it". The index list (FMT-BREAK-014) uses `IsMultiLineAfterAttributeFormatting` without the chain step. That is the recorded two-pass follow-up. | Later rewriters not run: Binary, Ternary (second pass), SwitchCaseWhen, ArrayInitializerBrace, PropertyLayout, GenericConstraint, DeclarationBrace, MemberLineStart. I probed, with `format.sh` twice, a fixed point every time: `int.MaxValue -⏎1` (stays split, binary), `int⏎.MaxValue⏎.GetHashCode` (stays split, chain), `[A(new[]⏎{⏎1, 2⏎})]` and `[A(new int[]⏎{ 1, 2 })]` (array initializer in an attribute argument, stay split). These join: `in⏎long a`, `[⏎params int[] a⏎]`, `(byte)⏎1`, `nameof(⏎String)`, `typeof(⏎String)` in an attribute, `sizeof(⏎int)`, `default`. Also `byte a⏎⏎, byte b`, `ushort a,⏎[A] [B]⏎ushort b`, and `this // c⏎[short a,⏎short b]`, under LF and CRLF alike. `FluentChain` reads no columns, so running the chain rewriter on the visited parameter cannot see a different layout than the real pass. | holds |
| Angle-bracket list collapse (refactored, not changed) | `CollapseDelimitedListToSingleLine`: the same `IsMultiLine(node)` and `CanSafelyCollapseInteriorList(…, IsMultiLineAfterAttributeFormatting)` as before | — | Byte-for-byte the same decision as the old `CollapseAngleBracketListToSingleLine`, with the join moved to `JoinDelimitedListOntoOneLine` unchanged | holds (comment: finding #4) |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Joining an indexer's bracketed parameter list | `LineBreakListRewriter.VisitBracketedParameterList` (formatter). `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider.JoinParameterList` (code fix). | Two owners with different boundaries for a spanning parameter. The skeptic raised this as an architecture finding, and the lead decided to fix it narrowly and file a follow-up (decisions 7 and 8). Not a new finding. |
| Comment, directive, or disabled-text guard of the list | `SyntaxNodeUtilities.InteriorContainsCommentOrDirective` (Core, through `CanSafelyCollapseInteriorList`). RH5419 fix `HoldsCommentDirectiveOrDisabledTextInWrappedParameterList`. | Same span (Guard scope). The second owner predates the run and is covered by the same follow-up. |
| Whether a list element spans lines as emitted | `IsMultiLineAfterLaterIndexerParameterJoins` (indexer parameters). `IsMultiLineAfterAttributeFormatting` (index list, angle-bracket lists, `HasElementSplitSignal`). | The difference is justified by FMT-BREAK-058 against FMT-BREAK-014. The index-list gap is the recorded FMT-BREAK-014 two-pass follow-up. |
| Joining the gaps of a delimited list | `JoinDelimitedListOntoOneLine` (new, extracted). `CollapseBracketedArgumentsToSingleLine` keeps an identical inline copy. | The copy predates the run; the diff adds none. See *Hints*. |
| `BracketedParameterListSyntax` consumers (`rg`) | `LineBreakListRewriter` (lines 125, 138, 798). `ArgumentAlignmentContributor` (aligns a list that stays split). `DeclarationBraceLineBreakRewriter` (opening bracket to `this`). RH5035 analyzer. RH5419 fix. | No other owner of the join |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `IndexerParameterListJoinTests`, 29 `AssertRuleResult` tests: the 4 spec examples; skeptic class A (`nameof`, attribute lists, `=`); the spanning side (ternary, chain); 3 parameters; containers; other parameter lists; GetOnly conversion; blank lines; the guard cells inside and outside the brackets | Exact one-pass output, with the second pass and every phase alone stable, under LF and CRLF | Any different output, a second-pass change, a per-phase change, or a line-ending drift | `AssertRuleResult`: exact text, LF and CRLF, second pass, `PhaseStabilityCheck` | adequate |
| `DocumentationComment…KeepsTheListSplit` (3 tests × Parse, Diagnose, None) | The list is not joined in any documentation mode, and each mode's output is exact | A join, or a different comment placement | `AssertRuleResult` with parse options | adequate (the per-mode outputs predate the run; see *Hints*) |
| `FormatNodeJoinsTheWrappedListOfADetachedIndexer` | `FormatNode` joins like the document entry point (FC-028) | Output other than `int this[int a, int b] => a;` | `Assert.AreEqual` on the trimmed full string, LF and CRLF | adequate for parity. Its summary overstates the caller (*Hints*). |
| `FormatNodeInDocumentAsyncJoinsTheWrappedListOfTheTargetIndexerOnly` (new) and `WrappedDeclarationAccessorListLayoutTests.FormatNodeInDocumentAsyncJoinsTheExpandedListOfTheTargetIndexerOnly` (changed) | Only the target indexer is joined; its neighbor stays as written | A join of the neighbor, or no join of the target | Exact document text, LF and CRLF | adequate |
| `RH5419…FormatterTests.VerifyFormatterJoinsAWrappedParameterList` and `…KeepsAReportedParameterListThatACommentADirectiveOrASpanningParameterHolds` | Formatting clears RH5419 on joined lists and keeps it on a comment list, a directive list, and a spanning-parameter list (FC-013) | A diagnostic left on the formatter's output, or a lost report | `VerifyFormatter`, `VerifyFormatterKeepsReportedShape` | adequate |
| RH5110 and RH5417: single fix (LF/CRLF) and two-diagnostic iterative plus Fix All tests | The fix result joins the indexer list, also under Fix All (FC-008) | A wrapped list in the result, or a Fix All divergence | `VerifyCodeFixWithEndOfLine`, `Verify` (batch base) | adequate |
| Changed existing tests (`IndexerParameterListLayoutTests`, `ListWrapByElementsTests`, `AutoAccessorListLayoutTests`, `WrappedDeclarationAccessorListLayoutTests`, `ParameterContinuationLineAlignmentTests`, `GetOnlyMemberExpressionBodyTests`, `AttributeListStructuralFinalOutputTests`) | Each keeps its old subject: a `// x` comment keeps a list split where the test is about a split list, and the expected value is joined where the test is about the join | The old split expectation surviving where FMT-BREAK-058 joins | `AssertRuleResult` or exact text | adequate. Each comment added to keep a split list keeps the test on the side its name describes. |

### Visible output is decided

Every changed or new expected value is covered:

- Indexer lists joined: FMT-BREAK-058, answers 1A and 3A.
- Lists kept split by a comment, a directive, or disabled text: 5A, with `main`'s output.
- Lists kept split by a spanning parameter: 2A.
- RH5110 and RH5417 results: 4A.
- The `Compute(first,⏎second)` column in `GetOnlyMemberExpressionBodyTests`: unchanged FMT-INDENT alignment applied to the joined line.
- `[A, B] int i, int j`: 3A.
- The three documentation-mode outputs: `main`'s unchanged output.

No rule page changes. The RH5404 result change has no test; finding #3 covers its documentation.

### Failure classes dismissed

- FC-005, FC-019, FC-020, FC-021: no failing member. The guard is the whole list, and the *Trivia in a gap* cells inside and outside the brackets are tested (Guard scope).
- FC-004: no token, comment, or directive moves. The join refuses every list that holds a comment, a directive, or disabled text, and it edits only gaps inside the brackets.
- FC-006, FC-022, FC-023, FC-036: no token rewrite, no literal or identifier change, no rename.
- FC-007, FC-009, FC-018, FC-030, FC-043: no code fix changed. RH5417, RH5110, and RH5404 change their results only through the formatter. RH5419's fix result is unchanged, because it joins before it formats.
- FC-008: Fix All is covered for RH5110 and RH5417 by two-diagnostic tests.
- FC-010: LF and CRLF in every formatter test, and my CRLF probe matched LF.
- FC-011: the decision has no loop.
- FC-012: the structural GetOnly conversion and the indentation of the expression behind the joined list are covered by tests.
- FC-013: RH5419 against the formatter is tested. No other analyzer checks an indexer's bracketed list: RH5105 to RH5109 register `ParameterList` only, and RH5408 only properties.
- FC-014: no new rule.
- FC-016, FC-027: `BracketedParameterListSyntax` has one parent kind. Containers and forms are tested: class, struct, record, record struct, interface, nested type, extension block, partial (both parts), abstract, and explicit interface implementation. The sibling index list (FMT-BREAK-014) is a recorded follow-up.
- FC-017: helpers are exact (Assertion adequacy).
- FC-024: partial and explicit implementations are tested.
- FC-025: expression-bodied and accessor-list indexers are tested.
- FC-026: `JoinDelimitedListOntoOneLine` re-reads the elements by index after every edit.
- FC-028: `FormatNode`, `FormatNodeInDocumentAsync`, and the whole document are tested.
- FC-029: no key/value layout.
- FC-031: finding #4. Every other changed summary and inline comment describes the new code.
- FC-032: the analyzer results come from runs after the production change (07 implementer, and a filtered rerun after the static move). The validator reruns the default set.
- FC-033, FC-034, FC-035: the expected values come from the spec and from `main`'s output, and the reproductions use the issues' own shapes.
- FC-037: no comment-only change was claimed.
- FC-038 to FC-042: no shape declared (5A). The join cannot carry a comment into an FMT-UNSUP span, because it refuses every list that holds one.
- FC-044: the spanning judgment runs the real later rewriters instead of modelling them (Guard scope).
- Matrices:
  - *Both sides of a removed token*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*: nothing is removed, built, or picked by position.
  - *Documentation-comment ownership*: no declaration, modifier, or attribute list moves.
  - *Tab width*: the join writes no column.
  - *Trivia in a gap* and *Parents of the handled node*: checked above.

### Architecture findings

_None_ new. Decision 12, a list decision that predicts two later rewriters of the same pass, is the lead's recorded narrow fix. I found no failing member of it: Guard scope, third row.

### Hints

- `LineBreakListRewriter.CollapseBracketedArgumentsToSingleLine` still holds an inline copy of the gap join that `JoinDelimitedListOntoOneLine` now owns. The copy predates the run and the diff adds none. It could call the helper.
- The summary of `IndexerParameterListJoinTests.FormatNodeJoinsTheWrappedListOfADetachedIndexer` says the test formats the indexer "as RH5419's code fix formats it". RH5419's fix passes `FormatNode` an indexer it has already joined. The test is a valid direct-call parity check (FC-028), not RH5419's input.
- The three documentation-comment tests pin outputs that differ by documentation mode: `/** d */` is moved under Parse and Diagnose and kept under None. This predates the run, the follow-up was dropped (decision 11), and the list is kept split in every mode.

### Follow-up candidates

- **Refinement of the recorded FMT-BREAK-014 two-pass candidate.** `07-implementer.md` says the angle-bracket lists "likely" share the defect. They cannot: type-argument, type-parameter, and function-pointer lists hold types, and a qualified name's `.` is joined earlier, by FMT-BREAK-052 in `ContinuationJoinRewriter`. Only the index list of an element access can hold a member-access chain. Structural cause, as recorded: the list-join decision is taken before the later chain rewriter of the same pass.

## thoenissen/Reihitsu#2123

### Scope

Same tree and diff as #1889. The one change (`VisitBracketedParameterList`) serves both issues, and every accessor-list indexer cell was audited with it.

### Findings

Findings #1, #3, and #4 under #1889 apply to this issue's requirement as well; they are one change. Finding #2 concerns RH5419 only and does not reach this issue. No further findings.

### Guard scope

As under #1889. The accessor-list cells that belong to this issue hold:

- `int this[int a,⏎int b] // c⏎{ get => a; }`;
- the interface `{ get; }` and `{ get; set; }`, which join the line of the joined declaration (FMT-BREAK-024);
- abstract and partial declaring parts.

### Policy ownership

As under #1889.

### Assertion adequacy

As under #1889. The cells of this issue are in `SpecificationExampleWrappedIndexerListsAreJoinedWhileMethodsKeepOneParameterPerLine`, `WrappedListOfIndexerWithAccessorBlockIsJoined`, `IndexersOfEveryKindOfContainerAreJoined`, the RH5417 tests, and the FMT-BREAK-024 tests.

### Failure classes dismissed

As under #1889.

### Architecture findings

_None._

### Hints

_None_ beyond #1889.

### Follow-up candidates

_None._

## Whole run

- State: `git rev-parse HEAD` = `4c1894c2…`; `git ls-remote origin refs/heads/main` = `6e1f798a…`, merged.
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Scope: the production diff is one file, and every test and spec path belongs to the run. The diff adds no `TODO` and no tracker number in source or tests.
- Probes, all fixed points on a second pass:
  - `scripts/format.sh`, twice, on `/tmp/aud10/f/a.cs` and on `/tmp/aud10/g/` (LF and CRLF copies).
  - `scripts/apply-fix.sh RH5404 /tmp/aud10/fx` (finding #3).
  - `scripts/apply-fix.sh RH5419 /tmp/aud10/r19` (finding #2).
- Verdict `pass, text cleanup`: findings #1 to #3 are spec and change-doc text, and #4 is one XML summary. None can reach compiled behavior, diagnostics, or rule metadata. For #4, `scripts/verify-text-only.sh` should prove the repair.
