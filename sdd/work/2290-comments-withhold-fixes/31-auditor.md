Role: auditor
Commit: ec92cac878feef52c920e87f64dd05409233be9d
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against dfaef9c: repair round 1, and the places where the merge of #2486 meets this change. Head ec92cac, base `origin/main` da0ea35; both match the remote, which I read at the start and at the end, and the base is merged. `scripts/lane-check.sh behavior-change` confirms the lane. No test of either side was lost in the merge: the test names of both sides were compared with those of the head, and every difference is a rename or an addition that `27-test-implementer.md` lists.

Run for this audit, outside the repository:

- `apply-fix.sh RH5104` on 21 fixtures (LF and CRLF), with shapes around findings 1 and 2 that the tests do not hold.
- Mutation runs in a clone, now deleted: a comment guard is removed, and the test classes of its rules run on the head, for the guards of finding 5 on da0ea35 as well.
- `apply-fix.sh` on the inputs of finding 5, with and without the guards.

No whole suite was run. The cost of a joint Fix All was not measured again; that rests on `22-implementer.md`.

### Findings of `19-auditor.md`

| # | Status | Why |
|---|---|---|
| 1 | closed | Every line RH5104-010 goes to is judged by the innermost member. Every row of the table has a test. Beyond them, a nested type, a delegate, a constructor initializer, a record parameter, an event accessor, a type parameter, a lambda body, an enum member, and an extension block get no fix; the shapes of decisions 12 and 22 stay offered |
| 2 | closed | The documentation of the declaration that starts the target line counts only on the comment's line. Two documentation comments in front of one member, and a statement on the line of a documented method's header, are offered too |
| 3 | closed | The joint fix is applied once and returned when it changes no such line. An input for which that skips a diagnostic that has to stay was looked for and not found |
| 4 | closed | Each guard it names has a test. With the guards of RH3002, RH3101, RH3104 to RH3107, RH3208, RH5030, RH5403, and the attribute-list split removed on the head, the new tests fail. RH5011 rests on `21-test-implementer.md`. Members it did not name are finding 5 |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | tests of SHARED-EMPTY-012 (RH5412 to RH5416, RH5418), SHARED-ORDER-009 (RH7102, RH7103, RH7109), SHARED-GETONLY-008 (RH3209, RH3210), RH3102-004, RH3103-005, RH7004-007 | FC-017, FC-016 | #4 | PR-introduced | Six more comment guards that no test pins any more: their no-fix tests hold only comments that RH5104 reports, so SHARED-FIX-017 alone satisfies them. Three of the guards still decide in code outside a string. See *Finding 5* | One no-fix test per row of the table, with the input shown there. No source change |

### Finding 5

With all six guards removed on the head, the test classes of these rules pass. On da0ea35, the tests of every row but RH7004 fail without the guard. The head itself is right: it offers no fix for any input below, under LF and CRLF. The last column is what the fix would do if the guard were lost.

| Guard | Input that SHARED-FIX-017 does not catch | Without the guard |
|---|---|---|
| `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.HasDocumentationCommentBehindSemicolon` (SHARED-EMPTY-012) | `}` / `// note` / `; /// <summary>d</summary>` / `class E;`, also with `/** */` and with `#pragma` in place of `// note` | the fix is offered, the documentation gets a line of its own |
| `OrderingMoveSafety.EndsItsLine`, the full span ends its line (SHARED-ORDER-009) | `int _a;` / `const int K = 1; /// <summary>b</summary>` / `int _b;` | `const int K = 1;     private int _a;` on one line, the documentation in column 0 |
| `GetOnlyMemberExpressionBodyCodeFixProviderBase`, `SharesLineWithSiblingMemberAcrossMultiLineComment` (SHARED-GETONLY-008) | `int P { get { return 1; } } /** <summary>` / `q</summary> */ int _q;`, and the mirrored one in front of the property | the fix is offered |
| RH3102, comment behind the `;` that the parser gives to the next token (RH3102-004; from #2486) | `; /// note` or `; /** note */` in a lambda inside an interpolated string that spans lines | the comment stays alone, in column 0 |
| RH3103 `ContainsCommentBehindType` (RH3103-005) | `Nullable<int> /** c */ a = 1;` in such a string; `/* c */` reaches the other branch of the same check | `int?`, a line break, and `/** c */ a = 1;` in column 0; with CRLF, a lone LF |
| RH7004, comment held by the closing brace (RH7004-007; from #2486) | `using var s = …; /** r */`, or `/// r`, as the last statement of such a lambda | the comment stands behind the new block's brace |

- **The first three rows** are reached in ordinary code: the comment documents the declaration behind it, so RH5104 does not report it. The other three are reached only inside an interpolated string that spans lines.
- **RH7004:** on da0ea35 a second condition refused the tested input as well. The merge deleted it with a correct reason, and the condition that remains is now the only one for this input. `26-implementer.md` names `P(); /// note` as the input that needs it, but another check of `TryCreateChanges` refuses that one.
- **Known gap:** `27-test-implementer.md`, *Not covered*, says that the merged no-fix tests were not read for this; no decision answers it.

The class: the comment guards in the code fixes and in the helpers they call, found by `rg`. Members that hold, with their comment part removed on the head:

- Finding 4's guards, as in the table above.
- RH2001, RH5101, RH5102, RH5107 to RH5109, RH5111, RH5401, RH5419, RH7105, RH7106, RH7309, RH7501, and the check in front of the semicolon of RH5412.
- By `19-auditor.md`, not repeated: RH2005, RH3004, RH3005, RH3102 (comment in front of the `;`), RH5105, RH5106, RH5115, RH5116, RH5307, RH6006, RH6013, RH6018 to RH6020, and RH6022.

No finding: the comment check of `TargetAttributePlacementCodeFixProviderBase` has no failing test either, but its analyzer does not report such a list, so no caller reaches it. For RH5113, no test fails without the check, and `19-auditor.md` found the fix withheld for another reason. Refusals in `StatementBracesCodeFixProviderBase` were not mutated.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Line outside the comment's member | first token of each line found, against the start of the innermost member with its attribute lists | RH5104-007, second paragraph | same | ok |
| Documentation that does not count | documenting comments of the target line's first token, above the comment's line | RH5104-007, first paragraph; `DocumentingCommentUtilities` | same; comments that document nothing count | ok |
| Joint Fix All changes a comment's line | the whole result | the comparison per diagnostic | same `ChangesCommentLineAsync` | ok |
| RH5114 gap | none, no comment reaches it | SHARED-FIX-017 | the directives share a line and a comment between them never documents, so RH5104 reports it in every mode | ok |
| RH7004, comment held by the closing brace | leading trivia of the brace on the line of the last statement | RH7004-007, last shape | same; a comment behind a declaration with statements below it is refused by SHARED-FIX-017, or by the interpolation check | ok, untested (finding 5) |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which member holds the code | `StartsOutsideMember` | one owner |
| Which comments RH5104 reports | `GetReportedCommentSpans`, read by `ReportedCommentLineUtilities` | one owner, unchanged by #2486 |
| Which comments belong to the line in front | `CommentLineUtilities` in `Reihitsu.Core` | one owner; another question than `ReportedCommentLineUtilities` |
| Whether a fix is offered beside such a comment | `ReihitsuCodeFixProviderBase` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5104CommentsMustBeOnTheirOwnLineSharedTargetLineTests` | RH5104-007, both paragraphs | a fix offered or withheld, another line | exact result or no fix, LF and CRLF | adequate |
| `ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange` | one application when no such line changes | ratio above 16 | ratio and exact text | adequate |
| The tests of decision 21 | each rule's own guard | the guard removed | `VerifyNoCodeFixIsOffered` | adequate |
| The examples in an interpolated string of RH5101, RH5102, RH5107 to RH5109 | the documentation mode decides | the guard removed | no fix in `Parse` and `Diagnose`, exact result in `None` | adequate |
| The same example of RH3103 | a comment inside the angle brackets | as above | as above | adequate for that place, none behind the type (finding 5) |
| No-fix tests of the six guards of finding 5 | the rule's own guard | the guard removed | `VerifyNoCodeFixIsOffered` | weaker than before the change (finding 5) |

Check 10: the expected values the merge changed follow from 4A and 11A (decisions 16 and 25), those of the repair from 18A (decisions 18, 19, and 24). No undecided output.

## Failure classes dismissed

- FC-001, FC-044 — the member is read from the tree, the changed lines from the fix's result.
- FC-002, FC-003, FC-027 — both sides of the member and documentation conditions have tests; the fixtures varied the member kind and nesting.
- FC-004, FC-005, FC-019 to FC-021 — a directive on the way still withholds the RH5104 fix; no other edit moves a comment.
- FC-006, FC-022 to FC-025, FC-036, FC-045 — the delta writes no new code.
- FC-007 to FC-009, FC-018 — the RH5104 fixtures converge, among them `/// c` below a `/// own` line.
- FC-010 to FC-014, FC-028 to FC-030, FC-038 to FC-043 — the branch changes no formatter code.
- FC-015 — see *Policy ownership*.
- FC-026 — unchanged since dfaef9c.
- FC-031 — the changed summaries describe the new code; no `TODO` and no tracker number.
- FC-032 to FC-035, FC-037 — results were gathered on this tree; no text-only claim is made.
- FC-046 — finding 3 is closed; the remaining cost is accepted by decision 20.

Check 9 (scope) and check 11 (cost of special cases): nothing found.

## Architecture findings

_None._ Finding 5 repeats the class of finding 4, so the lead decides it under `squad/findings.md`. No two components disagree in it; only tests are missing.

## Hints

_None._

## Follow-up candidates

_None._
