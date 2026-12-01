Role: test implementer
Commit: f4d83c19ae244dd0eba6b567769488b0c2715e1f
Verdict: tests written

Tests lane: every test pins existing behavior and passes on the unchanged code (13 new cases, all green). My prompt carried no intended fix or hoped-for verdict to ignore. Expected values come from FMT-BREAK-016, FMT-BREAK-021, and FMT-BREAK-030 and from the layout of the spec example `SpecExampleEqualsOfAnAnonymousObjectMemberAndOfALetClauseJoinsBothSides`. I wrote them by hand before running the tests, and the issue's option A, which the maintainer chose in `continuation-join.md`, decides the reported shape. I wrote the tests where decision 3 of `00-lead.md` puts them: a new focused class for the joins, and the `#pragma` rows next to their siblings.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnonymousMemberEqualsJoinTests.OneLineAnonymousObjectWithAWrapInFrontOfTheEqualsJoinsTheEquals` (A01, the issue's input byte-exact) | FMT-BREAK-016, FMT-BREAK-021; FC-034 | `AssertRuleResult` | pass |
| `AnonymousMemberEqualsJoinTests.EveryWrapOfTheMemberIsJoined` — rows `Behind the equals` (A02), `In front of and behind the equals` (A03) | FMT-BREAK-016, FMT-BREAK-021; FC-003 | `AssertRuleResult` | pass |
| `AnonymousMemberEqualsJoinTests.BlankLinesInTheGapGoWithTheJoin` — rows in front of `=` (A11), behind `=` (B08) | FMT-BREAK-016, FMT-BREAK-030 | `AssertRuleResult` | pass |
| `AnonymousMemberEqualsJoinTests.MultiLineRawStringValueStartsOnTheEqualsLine` (A08) | FMT-BREAK-016; FC-022 | `AssertRuleResult` | pass |
| `AnonymousMemberEqualsJoinTests.NestedAnonymousObjectJoinsTheEqualsOnEveryLevel` (A06) | FMT-BREAK-016, FMT-BREAK-021; FC-027 nesting | `AssertRuleResult` | pass |
| `AnonymousMemberEqualsJoinTests.TheJoinHoldsForEveryParent` — rows `Return` (C01), `Argument` (A13), `Select clause` (A09), `Switch arm` (C08) | FMT-BREAK-016; FC-016, FC-027 parents | `AssertRuleResult` | pass |
| `UnsupportedJoinedGapCommentTests.EveryRowOfTheTableIsUnsupported` — new rows `Pragma directive in front of the equals of an anonymous-object member` (B05), `Pragma directive behind the equals of an anonymous-object member` (B06) | FMT-UNSUP-017; FC-005, FC-020 | `AssertUnsupportedFor` | pass |

`AssertRuleResult` checks LF and CRLF, a second pass, and phase stability (FC-010, FC-017).

## Scenarios (bug fix)
_N/A: tests lane._ For the record, the issue's reported input (A01) formats to option A under LF and CRLF, and a second pass leaves it unchanged.

## Not covered, and why
- A04 (an already exploded object with several wrapped members, in front of and behind `=`): pinned by `ContinuationJoinTests.SpecExampleEqualsOfAnAnonymousObjectMemberAndOfALetClauseJoinsBothSides`.
- A05 (a projection member next to a wrapped named member): optional per the skeptic. A projection has no `NameEquals`, so it never reaches `NormalizeAnonymousObjectMember`, and the named member's join is covered above.
- A12 (tab-indented `=` line): not needed. Tab replacement runs before the line-break phase (FMT-PIPE-019).
- The remaining parents (C02 lambda body, C06 lambda in an argument, C05 collection-expression element, C07 array-initializer element, C03 interpolation, C04 first argument followed by another): left out. The skeptic recommended a small set only. `LineBreakAssignmentRewriter.VisitAnonymousObjectMemberDeclarator` normalizes every `AnonymousObjectMemberDeclaratorSyntax` without looking at the parent, but that is a dispatch argument, not a single-call-site proof under the role's rule. The skeptic's run showed all of these cells holding. Four parents are pinned.
- Trivia rows A10 (`// c` in front), B01 (`/** d */`), B02 (comment on its own line behind), B03 and B04 (`#if`/`#else` with disabled text in either gap), B07 (`// c` behind): B07 and the behind side of B02 are pinned at `UnsupportedJoinedGapCommentTests` line 318, the in-front side by the `/* c */` rows at lines 105 and 317, and by `UnsupportedNameEqualsCommentTests` and `UnsupportedAssignmentCommentTests`. The `#if false` disabled-text cell and the documentation-comment modes reach the same shared trivia scan that `DirectivesAndDocumentationCommentsInAGapAreUnsupported` pins for the return gap. Only the gap classification (`JoinedGap.AnonymousMemberEquals`) was unpinned for directives, which the two `#pragma` rows now cover. A10 and B01 are optional per the skeptic.
- Code-fix, Fix All, and analyzer parity (FC-007, FC-008, FC-013, FC-018): not involved, because no rule reports this wrap and no code fix produces it (the skeptic's *Surfaces*).
- FMT-UNSUP matrix cells (FC-038 to FC-043): the run declares no shape. FMT-UNSUP-017 already covers this gap with its entry-point and closure tests.
- FC-006, FC-023 to FC-026, FC-029, FC-036, FC-044: none can reach a pure line join of `name = value` with no rename, no member kind, and no token re-resolution.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.AnonymousMemberEqualsJoinTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.Precheck.UnsupportedJoinedGapCommentTests.EveryRowOfTheTableIsUnsupported"
```
Result: 62 passed, 0 failed. That includes the 11 cases of the new class and the `EveryRowOfTheTableIsUnsupported*` rows.

## Follow-up candidates
_None._
