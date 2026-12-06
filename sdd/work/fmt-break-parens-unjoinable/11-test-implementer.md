Role: test implementer
Commit: 422d58c
Verdict: tests written

Repair round 1, auditor findings 1 and 2 (`10-auditor.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. I took the auditor's suggested changes as suggestions only. I derived every expected value from the requirement text and computed each column by hand:
- a conditional's `?` and `:` stand at the first token of its outermost condition + 4 (FMT-INDENT-020);
- a bare nested conditional's operators stand one more level deeper;
- a parenthesized conditional's operators stand at the first token of its own condition + 4.

The expected values agree with the head's output, and I did not copy them from it (FC-035).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| NestedConditionalListLayoutTests.AccessorListWhoseAccessorAttributeHoldsABareNestedConditionalIsLaidOutOverSeveralLinesInOnePass (new, finding 1) | FMT-BREAK-018, FMT-BREAK-024, FMT-PIPE-004; FC-016, FC-027 | AssertRuleResult | passes on head; fails on `main` 47eb0e4 (first pass keeps `int Q { get; [A(T⏎…⏎: 3)] set; }`) |
| NestedConditionalListLayoutTests.AccessorListWhoseAccessorAttributeHoldsAParenthesizedNestedConditionalIsLaidOutOverSeveralLinesInOnePass (new, finding 1) | FMT-BREAK-018, FMT-BREAK-024, FMT-PIPE-004; FC-016, FC-027 | AssertRuleResult | passes on head; fails on `main` (stays on one line) |
| ParenthesizedNestedConditionalLayoutTests.ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndTheirElementListsKeepTheirLayout (replaces `…IsSpreadAndStable`, finding 2) | FMT-BREAK-018, FMT-BREAK-046, FMT-INDENT-022; FC-017 | AssertRuleResult | passes on head; fails on `main` |
| ParenthesizedNestedConditionalLayoutTests.CommentsInsideTheParenthesesOfASpreadNestedConditionalStayBehindTheirTokens (replaces `…AreKept`, finding 2) | FMT-BREAK-018, FMT-SPACE-013; FC-017, FC-004 | AssertRuleResult | passes on head; fails on `main` |

How each expected value is derived:
- **Accessor cells.** `int Q { get; [A(<cond>)] set; }` holds const `T` and `F`. Once the conditional spreads (FMT-BREAK-018), the declaration is no longer on one line. FMT-BREAK-024's second sentence then lays the list out over several lines: braces on their own lines, and each accessor starting its own line. FMT-BREAK-027 puts the accessor's attribute list on a line of its own, and `set;` on the line below it. The columns, inside `[A(T`:
  - bare: `T` + 4 for the outer operators, and one more level for the inner ones;
  - parenthesized: `F` + 4 for the inner operators.

  Each test is also a one-pass check (FMT-PIPE-004), because `AssertRuleResult` compares the first pass.
- **Tuple cell.** Tuple expressions keep the author's line breaks (`line-breaks.md`, *Non-goals*), so `: 3, 4);` stays on the conditional's last line.
- **Array cell.** The initializer now spans several lines. FMT-BREAK-046 puts `{` and `}` on lines of their own. FMT-INDENT-022 sets their column to `new`, with the element one level deeper. The element list keeps the author's layout, so the line reads `: 3, 4`, and `};` closes it.
- **Comment cell.** `/* e */` is trailing trivia of `(`. The space in front of it is kept, and the gap behind it gets the `(` rule's no-space (FMT-SPACE-013), which gives `( /* e */b`. Likewise `/* f */` stays behind `2`, giving `: 2 /* f */)`. The inner operators stand at `b`'s column + 4, which is column 35.
- **Both old tests.** I replaced their `AssertSecondPassIsStable` and prefix-count checks with exact `AssertRuleResult` (LF and CRLF, second pass, each phase run alone). I renamed them so the names describe what they now pin.

I ran all four tests on a temporary worktree of `main` (since removed). They fail there on the expected difference, so they would have caught the regressions the auditor named. They pass on 422d58c.

## Scenarios (bug fix)
_Not applicable (behavior change)._

## Not covered, and why
- **The accessor cells on the code-fix path:** no code fix changed (`05-test-implementer.md`, *Not covered*). The cells are a pure formatter layout.
- **An accessor attribute cell with an accessor body (FMT-BREAK-025):** the auditor checked it holds in one pass. The list is multi-line on `main` already, so the container's own layout does not depend on this run's early spread. That leaves the argument list inside the attribute, and `AttributeArgumentListHolding…InOnePass` pins that cell.
- **CRLF and idempotency:** covered by `AssertRuleResult` in every row.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ParenthesizedNestedConditionalLayoutTests|FullyQualifiedName~NestedConditionalListLayoutTests"   # 35 passed
scripts/test.sh --project architecture   # 282 passed
```

## Follow-up candidates
_None._
