Role: spec author
Commit: 6095179
Verdict: shape question

No spec, change doc, or ledger line is written yet. The answer decides which labels the requirement covers and whether a comment in the gap needs its own clause.

## Changed requirements

_None yet._ What each answer would touch is listed under `Internal choices`.

## Examples for the tests

_None yet._

## Examples checked

- **Table rows, `Before`:** every row was run through `scripts/format.sh`, twice. The second run changed nothing. The inputs compile (`scripts/compile-fixture.sh`).
- **Table rows, options A and B:** the expected outputs, written by hand, compile, and today's formatter leaves them unchanged. The `/** */` and two-comment rows were checked on `case` labels, the single-comment rows on `case` labels and on a labeled statement.
- **Row 12:** `scripts/apply-fix.sh RH3202` on a lambda block with `L :M();` gives `L : M();` today, under LF and CRLF. The results under A and B are derived, not run.

## Output questions

**1 · Formatter — the space in front of a label's colon**

Principle: does the formatter remove the space in front of the colon of every label, and does a comment in front of the colon change that?

- **A (recommended)** — no space in front of any label's colon. A comment there is treated as in front of every other tight token, such as the colon of a named argument: no space between the comment and the colon, and the space in front of the comment stays.
- **B** — no space in front of any label's colon, except when a comment stands in front of it: then one space on each side of the comment, as already decided for a comment behind the colon.

| Row | Construct and input | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | `case` label: `case 3 :` | `case 3 :` | `case 3:` | `case 3:` |
| 2 | `case` label with a pattern, with or without `when`: `case > 5 when x < 9 :`, `case string s :`, `case int? [] :` | `case > 5 when x < 9 :`, `case string s :`, `case int?[] :` | `case > 5 when x < 9:`, `case string s:`, `case int?[]:` | as A |
| 3 | `default` label: `default :` | `default :` | `default:` | `default:` |
| 4 | label of a `goto`: `K :M(x);` | `K : M(x);` | `K: M(x);` | `K: M(x);` |
| 5 | several labels and an empty statement: `J : I :;`, `case 3 : ;` | `J : I : ;`, `case 3 : ;` | `J: I: ;`, `case 3: ;` | as A |
| 6 | statement on the next line: `H :` ⏎ `M(x);` | `H :` ⏎ `M(x);` | `H:` ⏎ `M(x);` | `H:` ⏎ `M(x);` |
| 7 | comment, space in front of the colon: `G /* c */ : M(x);`, `case 7 /* c */ :` | kept | `G /* c */: M(x);`, `case 7 /* c */:` | `G /* c */ : M(x);`, `case 7 /* c */ :` |
| 8 | comment, no space in front of the colon: `F/* c */: M(x);`, `case 8/* c */:` | `F /* c */: M(x);`, `case 8 /* c */:` | as before | `F /* c */ : M(x);`, `case 8 /* c */ :` |
| 9 | `/** */` comment, or two comments: `case 10 /** e */ :`, `case 9  /* c */  /* d */  :` | `case 10 /** e */ :`, `case 9 /* c */ /* d */ :` | `case 10 /** e */:`, `case 9 /* c */ /* d */:` | as before |
| 10 | colon on a line of its own (code below) | kept on its own line | as before | as before |
| 11 | colon that ends no label: `x > 0 ? 1 : 2`, `$"{x :N2}"` | kept | as before | as before |
| 12 | code fix that writes new code with a label in it, such as RH3202 on `void M() => Run(() => { goto L; L :M(); });` | writes `L : M();` | writes `L: M();` | writes `L: M();` |

The rows are complete for the labels: C# has the `case` label, the `case` label with a pattern, the `default` label, and the label of a labeled statement. They are complete for the gap as well: it holds nothing, a space, comments, or a line break. Rows 10 and 11 are the other side of the boundary. Row 12 names one code fix as an example, not a complete list.

Row 10, input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 13
                :
                break;
        }

        goto E;
        E
            : M(x);
    }
}
```

Row 10, before and after, A and B: unchanged. The same holds when the line in front of the colon ends with a comment (`case 12 // h`) or a directive stands between the name and the colon.

Why A: a label then reads like a name with its colon, the same as `name: value`, and a comment in front of the colon follows the rule that already holds in front of every other colon written this way.

For the lead, not for the chat:

- **Nothing resolves the question.** FMT-SPACE-042 decides only the gap behind the colon. SHARED-TOUCH-003 records that the formatter keeps both `case 1:` and `case 1 :`. That the maintainer chose the fix is reported only by the issue.
- **Where the rows come from.** Labels: `LabelColonSpacingUtilities.IsGapBehindLabelColon` and the Roslyn types below `SwitchLabelSyntax`, plus `LabeledStatementSyntax`. Comments: `HorizontalSpacingRewriter`, which reads the left token's trailing trivia and the colon's leading trivia separately. Line breaks: FMT-SPACE-001.
- **Option A for comments** is what FMT-SPACE-013 and FMT-SPACE-014 give without a new exception. Checked on the named-argument sibling: `M(a /* c */ : a)` gives `M(a /* c */: a)` today.
- **Option B** needs an exception to both requirements, and would insert a space where SHARED-TOUCH-003 lets the comment touch the colon.
- **No failure mode found.** Removing the space cannot merge tokens: the lexer joins a `:` only with a following `:`, and no token that ends a label ends with `:`.

## Internal choices

- **Requirement:** a new FMT-SPACE-047, "No space in front of a label's colon", instead of extending FMT-SPACE-042, because the two gaps have different reasons. Alternative: extend FMT-SPACE-042. Under B, the comment clause goes into the new requirement, and FMT-SPACE-013 and FMT-SPACE-014 name it as an exception.
- **Existing requirements that go stale with either answer:**
  - FMT-SPACE-002: the rule order names the new requirement.
  - SHARED-TOUCH-003: its `Why:` says that the formatter keeps `case 1 :`. Under A, the label colon moves to the SHARED-TOUCH-002 table. RH6025's reports do not change.
- **Colon on a line of its own (row 10):** left out of the change, because whether to join it is a line-break decision and the issue asks only about the space. Alternative: join it.
- **Analyzers:** no rule reports the space in front of a label's colon today, and the issue asks for none, so this stays a non-goal (the formatter may do more than the analyzers). No rule page changes.

## Follow-up candidates

_None._
