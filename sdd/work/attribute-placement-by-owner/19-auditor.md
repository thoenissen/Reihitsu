Role: auditor
Commit: 320dc3403887a0ab63bef40f281c94a9bd00ffdf
Verdict: pass

## Scope

Repair delta since `59d5656c65253f73a491695b90c84a590548f846`, without what the merge brought in. Base `a957f4a0e3e1f8742b7f13e68f853665b469e08b`, read with `git ls-remote`, is merged. The merge changed none of the audited production files, and the lane check confirms `behavior-change`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The repair adds one shared requirement, SHARED-ATTR-030, and its pointers in 14 rule specs. It stays in the surface of the findings (the shape code-fix base), so the scope did not grow to a full audit.

Method: static tracing, plus a throwaway runner outside the repository on the Release assemblies of the merged tree. Per fixture and rule, it compared one Fix All with the fixes offered on the starting code, applied one after another from the top and from the bottom. 9 fixtures, LF and CRLF, 11 split rules and both merge rules.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | `SplitReportedLists` replaces the reported list nodes among the owner's child nodes. Run without a no-effect fix: `field:`, `event:`, `return:` lists on a local declaration, expression, labeled, `switch`, `try`, empty, and block statement, a statement in a switch section, and one embedded in `while` or `for`; the committed tests add RH5502, RH5504, RH5514, RH5516, and top-level statements |
| 2 | closed | The class is refused by one guard that the single fix and Fix All share. Every member the finding listed is withheld until the earlier list is split. No difference between Fix All and the single fixes in any fixture |
| 3 | closed | The 16 shape rules offer all five scopes. Fix All was also run in the scopes *containing member* and *containing type*: it changed exactly the lists of that member or type |

## Findings

_N/A — no confirmed finding._

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Split withheld on a line that begins inside a list with several attributes | `StartsOnALineBegunInsideAListWithSeveralAttributes`: the lists above the token at the start of the reported list's line, when they hold the line break in front of that line | none; read by the single fix and by Fix All through `TryGetFixableAttributeList` | as SHARED-ATTR-030 states. Withheld (run): break in front of or behind a comma, behind `[`, in front of `]`, inside the first or last attribute, inside a raw string or an array initializer; the other list on the same owner, a member, type, parameter, or type parameter in front, or with another rule's specifier, a comment, or a trailing comma. Offered (run): line begins with the `[`, inside a list with one attribute (a verbatim string included), behind the `]`, or inside a comment behind the list | ok |
| Which owners the split rewrites | the owner's child nodes | `IsAttributeListInScope`: any parent, by the specifier | agrees now | ok |
| Fix All scopes | five scopes for the shape rules, three for the other callers of `CreateFixAllProvider` | `main` | as on `main` (decision 17); RH3002, RH7101, RH7303, RH7310 unchanged | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a split is offered | `TryGetFixableAttributeList` | one owner |
| Whitespace in front of a further list | `BlankLineCodeFixUtilities.CopyLineIndentation`; `GetIndentationBehindSplits` is gone | one owner |
| Split construction | `AttributeTargetUtilities.CreateSplitAttributeLists`, called by the formatter and the shape base | one owner |
| Hidden-code and tab checks of a Fix All | `CreateFixAllProvider`; the old overload calls the new one | one owner |

`BlankLineCodeFixUtilities.GetLineStartToken` is no copy of the guard's lookup: it skips a token that reaches into the line, which the guard must not skip.

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifySplitFixWaitsForTheSplitOf…` (RH5506, RH5514, RH5531; nine shapes in RH5514) | SHARED-ATTR-030, SHARED-FIX-002 | Fix All splits the waiting list too early, a step reports other diagnostics, or a text differs | `VerifyEachFixAllApplicationWithEndOfLine`: one single fix and one Fix All per step, exact text, line endings | adequate |
| `VerifyNoSplitFixOnALineThatBeginsInside…` (two tests) | the other list counts whatever its rule, owner, or own fix | an offered fix | `VerifyNoCodeFixIsOffered` | adequate |
| `VerifySplitFixIsOfferedOnALineThatBeginsInsideNoListWithSeveralAttributes`, `VerifyFixAllSplitsAListWhoseLineBeginsBehindASplitListOverSeveralLines` | the offered side of the boundary | no fix, or other whitespace | one Fix All iteration, exact text | adequate |
| `VerifyMergeFixIsOfferedOnALineThatBeginsInsideAListWithSeveralAttributes` (RH5524) | only a split is withheld | no fix | `VerifyCodeFixWithEndOfLine` | adequate |
| `VerifyFixAllSplitsTheListsOfStatements` (seven rules), `…OfTopLevelStatements` | SHARED-ATTR-017, SHARED-FIX-005 on statements | an unchanged list | one Fix All iteration, LF and CRLF | adequate |
| `EveryListShapeFixAllSupportsTheScopesFromTheContainingMemberToTheSolution` | decision 17, for every provider of the base | a missing or an extra scope | `GetSupportedFixAllScopes` | adequate |

Every changed expected value is decided: withholding the fix by `sdd/policy.md`, *Code-fix coverage* (the shape is rare: the other list itself violates a shape or comment rule or breaks over lines in front of another list), the texts by SHARED-ATTR-017, and the scopes by the output of `main`. No rule page changed since the first audit.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016, FC-044 — tables above; the guard reads the tree of the starting code and computes no result of another split.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the split edits only lists without a comment or directive inside; comments behind, between, and in front of lists, `#region`, and `#if` around a member were run: nothing lost.
- FC-006, FC-022 to FC-025 — attributes are copied as written; raw and verbatim strings and array initializers were run.
- FC-007, FC-008, FC-009, FC-026, FC-027 — covered by the runner; an offered fix never became withheld by another one, and none was without effect. Fixes released after one application are those SHARED-ATTR-030 and SHARED-FIX-002 describe.
- FC-010 to FC-014, FC-028, FC-030 — no formatter file changed in the repair, and the fix still formats nothing.
- FC-017, FC-031 to FC-035 — table above; the changed summaries and comments describe the new code; expected texts come from the spec, and the audited assemblies are the merged Release build.
- FC-018, FC-029, FC-036, FC-045 — no rename, paired layout, or type is involved.
- FC-037 — no text-only claim. FC-038 to FC-043 — no unsupported shape is touched.
- FC-046 — the guard adds one token lookup per list; `15-implementer.md` measured no difference at 2,000 diagnostics, and one owner with 2,000 lists stays below `main`.

Reused from `10-auditor.md`: everything about the analyzers, the placement fixes, the formatter, and the merges, whose files the repair did not change.

## Architecture findings

_None._

## Hints

- `11-test-implementer.md` says no public `FixAllContext` constructor takes a span. One does: `(Document, TextSpan?, CodeFixProvider, FixAllScope, string, IEnumerable<string>, DiagnosticProvider, CancellationToken)`. A test could therefore run Fix All in the scopes of a member and a type; the committed test only checks that they are offered, and this audit ran them once without a defect.
- The summary of `StartsOnALineBegunInsideAListWithSeveralAttributes` gives the reason for every list ("the split of that list moves the attribute list to another line"); it does not hold for a line that begins inside the last attribute or inside a parameter's list. The spec says that such lines are withheld as well.

## Follow-up candidates

_None._
