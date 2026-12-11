Role: test implementer
Commit: 5e807ed
Verdict: #2149: tests written; #2146: tests written (unchanged)

Repair round 2. It covers auditor finding 2 (`11-auditor.md`, decision 18) and the FMT-BREAK-014 cells `12-spec-author.md` names (answer 3A). The prompt named the change to make. It carried no intended fix, suspected cause, or hoped-for verdict. No existing assertion changed. The shared `Prefix` of `IndexListLambdaAttributeLineBreakTests` is unchanged too; the depth-2 cells use a new `NestedCallsPrefix` constant that declares `P`.

## thoenissen/Reihitsu#2149

### Tests

Head is 5e807ed (production source unchanged since 234aa2d). I ran the same 18 tests of both files on `main` 962b685 (a scratch worktree with the two test files copied in, now removed). That shows which cells the run changes.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `IndexListLambdaAttributeLineBreakTests.AttributedLambdaSplittingTwoNestedCallsLeavesTheIndexListJoined` (`m[P(N(⏎[A] (int x) => x, 1), 2),⏎3]` → `2), 3]`) | FMT-BREAK-014; FC-017, FC-027 | `AssertRuleResult` | passes on head; fails on `main` with `2),⏎3]` (the auditor's difference) |
| `IndexListLambdaAttributeLineBreakTests.AttributedLambdaSplittingTwoNestedCallsLeavesConditionalAndImplicitIndexListsJoined` (`m?[…]` and `new C { [P(N(…)…)…] = 2 }`) | FMT-BREAK-014; FC-027 | `AssertRuleResult` | passes on head; fails on `main` |
| `IndexListLambdaAttributeLineBreakTests.AuthorWrittenLineBreakInTheOuterOfTwoNestedCallsKeepsTheIndexListWrapped` (`m[P(N([A] (int x) => x, 1),⏎2),⏎3]`, the auditor's boundary) | FMT-BREAK-014; FC-003 | `AssertRuleResult` | passes on head and `main` |
| `IndexListLambdaAttributeLineBreakTests.AuthorWrittenLineBreakInTheInnerOfTwoNestedCallsKeepsTheIndexListWrapped` (`m[P(N([A] (int x) => x,⏎1), 2),⏎3]`) | FMT-BREAK-014; FC-003 | `AssertRuleResult` | passes on head and `main` |
| `IndexListLambdaAttributeSurroundingConstructTests.SpecExampleConditionalAndArrayInitializerAroundAnAttributedLambdaLeaveTheIndexListJoined` (FMT-BREAK-014's new example, verbatim) | FMT-BREAK-014 | `AssertRuleResult` | passes on head; fails on `main` (first three lists `,⏎1]`) |
| `IndexListLambdaAttributeSurroundingConstructTests.ConditionalWrittenOnOneLineAroundAnAttributedLambdaLeavesTheIndexListJoined` (`m[c ? [A] (int y) => y : null,⏎1]`) | FMT-BREAK-014 | `AssertRuleResult` | passes on head and `main` (auditor row 4; the run's judgment now owns it) |
| `IndexListLambdaAttributeSurroundingConstructTests.ArrayInitializerWrittenOnOneLineAroundAnAttributedLambdaLeavesTheIndexListJoined` (`m[new Func<int, int>[] { null, [A] (int y) => y },⏎1]`) | FMT-BREAK-014 | `AssertRuleResult` | passes on head and `main` (auditor row 5) |
| `IndexListLambdaAttributeSurroundingConstructTests.ArrayInitializerAndConditionalAroundAnAttributedLambdaLeaveAConditionalIndexListJoined` (`m?[new …{ … N(⏎y) },⏎1]`, `m?[(c ? [A] … N(⏎y) : null),⏎1]`) | FMT-BREAK-014; FC-027 | `AssertRuleResult` | passes on head; fails on `main` |
| `IndexListLambdaAttributeSurroundingConstructTests.AuthorWrittenLineBreakBehindTheAttributeListInsideAnArrayInitializerKeepsTheIndexListWrapped` (`m[new …{ null, [A]⏎(int y) => y },⏎1]`) | FMT-BREAK-014; FC-003 | `AssertRuleResult` | passes on head and `main` |

`AssertRuleResult` checks the first pass, a second pass (FMT-PIPE-004), and per-phase stability, under LF and CRLF. So every cell carries its idempotency and CRLF variant.

Where expected values come from:
- The line breaks come from FMT-BREAK-014 (the cause-based rule and its two-bullet boundary), answer 1A, answer 3A, and the auditor's suggested cells.
- The columns are the indentation phase's, as the spec example notes.
- I checked every input with `scripts/compile-fixture.sh`: all compile.
- I formatted every input twice with `scripts/format.sh` on the head: the output is stable.
- The output's line breaks match the spec's statement for each cell.

The failure on `main` for the depth-2 cell is the issue's own difference: `2),[[ ]]3]` was expected, and `2),[[⏎]]3]` was observed.

`Prefix` is the long shared fixture header that the earlier tests in `IndexListLambdaAttributeLineBreakTests` use.

### Not covered, and why

- **Collection-expression cell** `m[(Func<int, int>[])[null, [A] (int y) => y],⏎1]`: excluded by the prompt and by decision 12. It stays with the follow-up; its expected index output is `], 1]` by decision 19.
- **Nested-conditional boundary** `m[c ? d ? [A] (int y) => y : null : null,⏎1]` and the **author-written break in a conditional** `m[c ? [A]⏎(int y) => y : null,⏎1]`: both are pinned by the verbatim spec-example test. They get no separate test, because the spec example is the test (`coverage-first.md`).
- **Implicit element access with an array initializer**: pinned by the spec-example test. With a conditional it is reached through the same judgment. The auditor notes that the judgment does not depend on the parent (`CanSafelyCollapseBracketedArguments`). The implicit parent is covered for the array-initializer member and for depth 2.
- **Comment or directive in the gap (FC-004, FC-005)**: the guard `InteriorContainsCommentOrDirective` is unchanged and shared by every cell. `EndOfLineCommentInsideAnAttributedLambdaKeepsTheIndexListWrapped` and `PragmaDirectiveInsideAnAttributedLambdaKeepsTheIndexListWrapped` already pin it for this judgment.
- **Code-fix surface** (RH3202, RH5111 on the conditional cell): no code fix changed. They inherit the formatter's output (decision 16). The spec author checked the RH3202 cell with `apply-fix.sh` (`12-spec-author.md`).
- **Other failure classes**: as in `04-test-implementer.md`. This round adds cells to an unchanged judgment and no new condition.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~IndexListLambdaAttribute"
```

On head 5e807ed: 18 passed, 0 failed. `scripts/test.sh --project architecture`: 282 passed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2146

### Tests

None new. The FMT-BREAK-063 tests from `04-test-implementer.md` are unchanged.

### Not covered, and why

Nothing in this round concerns this issue.

### Commands

As in `04-test-implementer.md`.

### Follow-up candidates

_None._
