Role: auditor
Commit: 22bf0f57e06a6fef1435d21ff2e718dd7262136d
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2252

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Core/UsingDirectiveOrderingUtilities.cs`, summary of `GetLineIndentation` | FC-031 | – | PR-introduced | The summary lists where the first directive can stand: it "starts its line or follows a comment or an opening brace on it". The run makes the RH5114 fix call the method for a first directive behind the `;` of an extern alias directive or of a file-scoped namespace's head (`namespace⏎    N; using System;`), which the amended SHARED-USING-010 names and the summary does not. Comment only: no code, diagnostic, or metadata depends on it | Name the extern alias directive and the namespace's head in that sentence |
| 2 | low | `sdd/specs/shared/using-directive-ordering.md`, SHARED-USING-010, first sentence | FC-031 | – | PR-introduced | The amended sentence says a directive behind an extern alias directive or a file-scoped head is moved "by the RH5114 code fix or by the formatter (FMT-USING)". FMT-USING never moves it: FMT-USING-003, amended in the same diff, and FMT-BREAK-064 give that gap to the line-break phase, which places the directive by FMT-INDENT. The formatter writes `using System;` in the first column for `namespace⏎    N; using System;`, not at the four spaces the sentence asks for. Spec text only: the code follows FMT-USING-003 and FMT-BREAK-064 | Limit the formatter half of the sentence to a directive behind another using directive |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH5114 reports a directive (`StartsOnLineOfPreviousElement`) | line of the token in front of the directive, line of its first token | code fix: the same method | same method | ok |
| same | the `;` of a using directive, an extern alias directive, a file-scoped head (`EndsHeaderElement`), or, with a missing semicolon, the last written token of a using directive | formatter: `FollowsHeaderSemicolon` with `AreSeparatedByEndOfLine` for the first directive, using phase for the others | agree on every one-line gap; formatted output of the fixtures below is not reported | ok |
| Fix withheld at skipped text (`TryGetEditablePreviousToken`) | a syntax error that intersects the gap, from the `;` through the directive's start | placement fix: `HoldsOnlyWhitespace` | same outcome: parsing 9 headers x 16 skipped texts gave 110 gaps with skipped text, each with an intersecting error | ok |
| `FollowsHeaderSemicolon` before and after | the token in front, and whether both elements are using directives | – | same truth table for all three parents and for any other token | ok, formatter output unchanged |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which token ends a header element | `SyntaxTokenPositionUtilities.EndsHeaderElement`, read by `MemberLineStartRewriter`, the RH5114 analyzer, and `TargetAttributePlacementAnalyzerBase`. The other lists of these node kinds (`SyntaxIndentationUtilities`, `RegionDirectiveUtilities`, `JoinedGapUtilities`) decide other questions | one owner |
| Whether a directive shares the line of the element in front | `StartsOnLineOfPreviousElement`, analyzer and fix | one owner |
| Indentation of a split-off directive | `GetLineIndentation`, RH5114 fix and `UsingDirectiveOrderingRewriter` | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DirectiveBehindExternAliasDirectiveIsDetectedAndFixed`, `ChainOfDirectivesBehindExternAliasDirectiveIsSplitInOneFixAllIteration`, `ZeroGapBehind...`, `DirectivesBehindFileScopedNamespaceHeadAreDetectedAndFixed` | every directive is reported; single fixes and one Fix All pass give the exact text | a missing or extra report, another text, a second Fix All iteration, a foreign line ending | exact text, one fix per diagnostic, LF and CRLF, `NumberOfFixAllIterations = 1` | adequate |
| `ExternAliasDirectivesInFrontOfTheMovedDirectiveStayWhereTheyAre`, `EveryKindOfDirectiveBehindExternAliasDirectiveIsDetectedAndFixed` | report and exact fix; no reference provides the alias | another text | exact text, LF and CRLF, compiler diagnostics off | adequate |
| `DirectiveBehindWrappedFileScopedNamespaceHeadTakesTheIndentationOfItsLine` | SHARED-USING-010 for the first directive | another column | exact text, LF and CRLF | adequate; see *Hints* |
| `CommentBehindFileScopedNamespaceHeadWithholdsTheFix`, `CommentBehindExternAliasDirectiveWithholdsTheFix` | reported, no action | no report, or an action | marked diagnostics and empty action list | adequate |
| `NoDiagnosticWhenALineBreakSeparatesTheDirectiveFromTheElementInFront`, `NoDiagnosticForExternAliasDirectiveBehindFileScopedNamespaceHead`, `NoDiagnosticForExternAliasDirectives` | the other side of the boundary | any report | `Verify`; the first in two documentation modes | adequate |
| the two formatter tests | formatter output is not reported | a report on the output, another text | `VerifyFormatter` | adequate |

### Architecture findings

_None._

### Hints

- The RH5114 fix places a first directive at the indentation of the line it stood on, also where that line begins with other code. RH5204 then reports the new line for `namespace⏎    N; using System;` (four spaces at depth zero) and for `{ extern alias X; using System;` on the brace's line (first column at depth one). It reports neither input. This is no finding: which diagnostics of other rules a fix leaves is a non-goal of SHARED-FIX, and the output is decided. The unchanged part of SHARED-USING-010 gives exactly this column, and the unchanged test `DirectiveInSingleLineNamespaceHeaderIsMovedWithoutIndentation` pins the same reading for a line that begins with the namespace's head and brace. No example in the spec shows it, and neither the change doc nor *Decisions taken* names it.
- A directive behind a using directive whose semicolon is missing keeps its report through the second half of `StartsOnLineOfPreviousElement`; no test holds that branch (decision 4). By reading, it gives what `main` gives.

### Follow-up candidates

_None_ beyond those in `00-lead.md`.

## thoenissen/Reihitsu#2251

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `src/Reihitsu.Core/Enumerations/TargetAttributePlacementMode.cs`, summary of `SeparateLine` | FC-031 | – | PR-introduced | "Attribute list and following token must be on separate lines" is only half of what the mode now asks for: it also turns on `HasViolationInFrontOfList`, so a list of the file must not share the line of the directive in front of it (SHARED-ATTR-031). Comment only: no code, diagnostic, or metadata depends on it. `SingleLine` still holds | Say that the list stands on its own line: apart from the token behind it and, for a list of the file, from the directive in front of it |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| List shares the directive's line (`HasViolationInFrontOfList`) | parent is the compilation unit, separate-line mode, the token in front, the lines of `;` and `[` | formatter: `FollowsHeaderSemicolon`; code fix: the same method | agree; the gap behind a `]` is left to the list in front on both rules | ok |
| List shares the line of the token behind (`HasViolationBehindList`) | lines of `]` and the next token, single-line interpolation, comment, directive, or disabled text in the gap | code fix: the same method; before: the same conditions inline in the analyzer | reports unchanged for all 15 rules of the base; `]` and the end of the list are on the same line, also for a missing `]` | ok |
| Separate-line fix withheld (`HoldsOnlyWhitespace`) | exactly the trivia each rewritten gap replaces, and only for the gaps that break the rule | the rewrite in `PlaceAttributeListAsync`, which asks the same two methods | agree: every replaced trivia list is inspected, no other one withholds the fix | ok |
| Comment on a changed line | whole changed lines, by comparing the result | `ReihitsuCodeFixProviderBase` (SHARED-FIX-017), single fix and Fix All | not touched; covers both gaps and the inside of the list | ok |
| Same-line fix (RH5523) | joinable gap, as before | – | unchanged; between `]` and a parameter the parser skips nothing (09-test-implementer, twelve inputs) | ok |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which gap of a list breaks the placement | `TargetAttributePlacementAnalyzerBase`; the code-fix base is the only other caller. The code fix's own copy of the comment check is gone | one owner |
| What the separate-line fix refuses to delete | `HoldsOnlyWhitespace` for both gaps | one owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ListBehindUsingDirectiveIsReportedAndFixed` (both rules), `ListBetweenUsingDirectiveAndCode...` (both rules), `ListWithoutSpace...`, `ListOverSeveralLines...`, `LaterLinesOfAList...`, `ListBehindIndented...`, `ListBehindEveryKind...`, `ListBehindExternAlias...` | one report, both breaks in one application, later lines as written, first column | another text, a second report, a second application | exact text of one application | adequate |
| `ListThatEndsTheFile...` (two tests) | nothing is written behind the list | any added text | `VerifyExactCodeFix` | adequate |
| `ThreeListsBehindUsingDirectiveAreSplitInOneFixAllIteration` | first, middle, and last list; single fixes and Fix All agree | another text or a second iteration | exact text, LF and CRLF | adequate |
| `CommentOnALineTheFixWouldChangeWithholdsIt`, `CommentBehindTheLastLine...`, `CommentOnALaterLine...`, `TriviaBelowAList...`, `CommentThatDocumentsTheDeclaration...` | trivia on a changed line withholds the fix, trivia elsewhere stays | an action, or moved or lost trivia | empty action list in every documentation mode; exact text | adequate, both sides of the boundary |
| `SkippedTextInFrontOfTheList...`, `SkippedTextBehindTheList...`, `SkippedTextBelowTheList...` | skipped text is never deleted, and withholds only in a gap the fix replaces | an action, or a lost `)` | empty action list and exact text, LF and CRLF | adequate; each withholding test was seen failing without its guard (09-test-implementer) |
| `NoDiagnostic...` tests of RH5501, RH5503, RH5505; `ModuleListBehindAnAssemblyListIsFixedOnlyBehindIt`; `AssemblyListInFrontOfAModuleList...` | the edges of SHARED-ATTR-031: line break, other list, member list, list in a namespace | any report, or a changed neighbor gap | `Verify`, exact text | adequate |
| the two formatter tests | formatter output is not reported, a comment stays on the directive's line | a report on the output, another text | `VerifyFormatter` | adequate |

### Architecture findings

_None._

### Hints

- Skipped text in a gap is recognized in two ways: the RH5114 fix looks for a syntax error that touches the gap, the placement fix for anything but whitespace in it. The outcomes agree on every input tried; no defect.

### Follow-up candidates

_None_ beyond those in `00-lead.md`.

## Whole run

### Scope

Full audit. Head `22bf0f57e06a6fef1435d21ff2e718dd7262136d`, base `origin/main` `d5716cbea21acf850848d93e750f7910f8a23bf8`, confirmed with `git ls-remote`, equal to the merge base. The working tree was clean. The diff is what the handovers describe; `scripts/lane-check.sh behavior-change` confirms the lane.

### Requirements

Every requirement the change doc lists holds in the code. Goals of the issues that differ are recorded: the comment that stays on the directive's line (decision 1), the gap between two lists (decision 2), and the line start of an extern alias directive (follow-up the maintainer asked for).

### Visible output

- Diagnostics and fixes behind an extern alias directive, a file-scoped head, and a directive in front of a list: maintainer answers 1 to 4. Rule pages: answer 5; the text matches it, for both rules.
- `namespace N; /* c */ using System;`: pattern of answer 3, recorded in decision 6 and in the change doc. Behind an extern alias directive: the same.
- A documentation comment behind the list keeps the fix: SHARED-FIX-017, unchanged (decision 7).
- Withheld fixes at skipped text and for lists over several lines with a comment: rare classes, in the change doc.
- Indentation behind a wrapped namespace head: SHARED-USING-010; see the hint under #2252.
- No formatter output changes; the four new formatter expectations are FMT-BREAK-064, FMT-BLANK-023, and FMT-BLANK-024 as `main` applies them.

### Executed

All fixtures are outside the repository.

- `scripts/apply-fix.sh` for RH5114, RH5501, and RH5503 over 14 fixtures, and RH5501 over 7 more, LF and CRLF: extern alias, file-scoped, wrapped and braced heads, three mixed lists, `#if` below and inside the list, top-level statements behind the list, a local function's list behind it, a form feed between two lists, a tab, a comment in each gap. No invalid result and none that does not converge. One `line-ending-drift`, on a file that holds no line break, where the fix writes the platform's default.
- `scripts/format.sh` twice over 11 of them: the second run changes nothing, and none of the three rules reports the output.
- RH5104 on the inputs whose fix is withheld for a comment: its fix moves the comment away, so the other fix is offered next.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~TargetAttributePlacementCodeFixProviderBaseCostTests"`: 1 passed. The default run leaves it out, and no role had run it.

### Failure classes

Checked and holding: FC-001, FC-002, FC-003, FC-004, FC-005, FC-007 (own diagnostic: one application each), FC-008, FC-009, FC-013, FC-015, FC-016 (the other separate-line rules share the guard; RH5523 loses nothing), FC-017, FC-019, FC-020, FC-021, FC-026 (tokens are replaced by identity in one tree), FC-027, FC-030, FC-032 (Release run after the last compiled change), FC-033, FC-034, FC-035, FC-046 (the neighbor is found by position through `SyntaxTokenNavigationUtilities`, so a long list of directives or attribute lists stays linear). FC-031: findings 1 to 3.

### Failure classes dismissed

- FC-006, FC-022, FC-023, FC-024, FC-025, FC-029: only whitespace between two header elements is rewritten; no token, literal, name, or expression changes.
- FC-010, FC-011, FC-012, FC-014, FC-028: the formatter's decision is the same function with another spelling; no phase, order, or entry point changes.
- FC-018, FC-036: nothing is renamed.
- FC-037: the diff is not claimed as text-only.
- FC-038 to FC-043: no shape is declared, and no code fix asks the formatter for this layout.
- FC-044: the guards read trivia and syntax errors of the parsed tree and model no other component's result.
- FC-045: no type is read.

### Other checks

Scope: no edit outside the run's issues but the adjacent fix of decisions 13 and 14, which has tests. Cost of special cases: `HoldsOnlyWhitespace` is a cheap check that withholds the fix; no code serves a rare class otherwise. No `TODO`, no tracker number, no commented-out code.
