Role: spec author
Commit: a4a8774
Verdict: change doc written

The shape question of the first round (a statement behind the last statement of the previous switch section) is answered with A and built into RH5103-001. Change doc: `sdd/changes/2026-12/statement-on-predecessors-last-line.md`, `Status: Draft`. If the merge falls in January, it moves to `sdd/changes/2027-01/` and its `Date` changes.

## Changed requirements

- RH5103-001 — A statement that starts on the last line of its predecessor is reported — changed: the predecessor's last line decides, top-level statements are a list, and a statement without a predecessor is not reported.
- RH5103-003 — The fix moves the statement onto its own line — changed: a top-level statement moves to the first column. In the existing example, the second `M();` behind the unbraced `if (x > 1)` is now reported and moved.
- RH5103-005 — No fix in a block whose opening brace is on the line — example added with a predecessor that spans two lines; the requirement is unchanged.
- FMT-BREAK-006 — One statement per line — clarified: names top-level statements. The formatter's output does not change.
- FMT-BREAK-007 — One member per line — clarified: points to FMT-BREAK-006 for an empty top-level statement, which the formatter already leaves where it is.

No new or retired ID. SHARED-STMT-007 is unchanged: only the RH5103 fix moves a top-level statement, so RH5103-003 states that column. The rule page's *Description* is updated.

## Examples for the tests

RH5103-001, RH5103-003, RH5103-005, FMT-BREAK-006 (top-level example). Change doc entries 3 and 4 for the withheld fixes at top level (RH5103-004, RH5103-005).

The changed RH5103-003 example is asserted as a whole by an existing test in `RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzerTests`, whose expected values change.

## Examples checked

The new diagnostics are not built, so the examples ran against a disposable copy of the repository in `/tmp`, with a minimal version of the changed rule. Nothing of it is in the branch, and it is no evidence for the implementation.

- Every `csharp` block of `RH5103.md` and of the change doc (21 blocks), `scripts/apply-fix.sh --diagnostics-only RH5103` and `scripts/apply-fix.sh RH5103 --max-iterations 40`, LF and CRLF, in the copy: the reported positions are the marked ones. RH5103-006's first block shows the C# 10 result and reports two more under the newest version, as the requirement states.
- RH5103-003 (three pairs) and change doc entries 1 and 2: the fix result equals the shown output. RH5103-004, RH5103-005, and change doc entries 3 and 4: reported, no fix offered.
- FMT-BREAK-006 top-level example, `scripts/format.sh` twice on this branch: equals the shown output, and the second run changes nothing.
- `scripts/compile-fixture.sh` on the 21 blocks: 14 compile. The 7 with top-level statements are parsed only: each has the single error CS8805 (top-level statements need an executable), which comes from the script's library compilation.
- The other specs' RH5103 examples have no predecessor that spans lines and no top-level statements, so none is stale.
- The changed rule in the copy reports nothing in this repository's `src/` (1075 files).
- `scripts/test.sh --project architecture`: 368 passed. `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 passed.

## Output questions

Change doc entries 1 and 2 are covered by the maintainer's decision on thoenissen/Reihitsu#1116 (Q1, Q3); the first column in entry 2 by the unchanged SHARED-FIX-007 and FMT-INDENT-002. Entry 3 withholds the fix under unchanged requirements. Entries 4 and 5 are open:

**1 · RH5103 · Code must not contain multiple statements on one line — an empty statement between the two statements**

Input:
```csharp
using System;

Console.WriteLine("a"); ; Console.WriteLine("b");
Console.WriteLine("{0}",
                  1); ; Console.WriteLine("c");

class C
{
    void N()
    {
        M(); ; M();
    }

    void M()
    {
    }
}
```

Before (`main`): only the second `M();` is reported, and no fix is offered. The formatter leaves all three pairs on one line.

After, A (recommended): all three are reported, and no fix is offered.
```csharp
Console.WriteLine("a"); ; {|RH5103:Console.WriteLine("b");|}
Console.WriteLine("{0}",
                  1); ; {|RH5103:Console.WriteLine("c");|}

        M(); ; {|RH5103:M();|}
```

After, B: none of the three is reported, so the diagnostic on the second `M();` goes away as well.
```csharp
Console.WriteLine("a"); ; Console.WriteLine("b");
Console.WriteLine("{0}",
                  1); ; Console.WriteLine("c");

        M(); ; M();
```

On both sides of the boundary, the same under A and B: `M(); M();` is reported and fixed, and `; M();` on a line of its own is not reported.

Why A: two real statements share the line whatever stands between them, and the rule already reports this in a block; the author removes the stray `;`.

**2 · RH5103 · Code must not contain multiple statements on one line — the description on the rule page**

Before (`main`):
```text
This rule checks whether sibling statements in a block or switch section start on the same line.
```

After, A (recommended):
```text
This rule reports a statement that starts on the line on which the statement before it ends. It checks the statements of a block, the statements of a switch section, and top-level statements.
```

After, B: unchanged from today.

Why A: today's sentence would be wrong for both new cases. The rest of the page and the diagnostic's message stay as they are.

For the lead, not part of the questions: question 1 touches RH5103-001, SHARED-DIAG-010 (a layout rule does not report a shape the formatter keeps), and FMT-BREAK-006 (an empty statement and its neighbour stay as written). RH5103-001's own example already shows the block case as reported. The draft is written on A for both; B on question 1 changes RH5103-001, RH5103-004, and change doc entry 4.

## Internal choices

- The top-level column is stated in RH5103-003. Alternative: extend SHARED-STMT-007, rejected because no other fix that uses it moves a top-level statement.
- Top-level statements are part of RH5103-001 and not a requirement of their own, because the reason is the same.
- FMT-BREAK-007 gets the pointer to FMT-BREAK-006, because without it the two would contradict each other on an empty top-level statement.

## Follow-up candidates

_None._
