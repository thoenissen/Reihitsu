Role: skeptic
Commit: b7e8019bffcff02bdbb5b73dbb7be8a6f87b562b
Verdict: output question

The two rules hold up; build them as the draft states. Before the tests, the second batch needs question 1 of `02-spec-author.md` widened to three more rules (below), and one reason in RH5122-004 is wrong.

## Premise

Real, and reachable: the two rules run in every project that uses the analyzers.

- No rule reports the shapes today. `scripts/apply-fix.sh --diagnostics-only` with RH5103, RH5204, RH5402, RH5403, RH5405, RH5011, RH5014, and RH5021 over `case 1: {`, `case 2: { return 2; }`, `case 3: if (b) return 3;`, and labels behind `{`, a label, `return …;`, `}`, `throw …;`, `goto case 8;` reports neither the label nor the first statement for the line it stands on. RH5513 reports the attribute list of `case 6: [Obsolete] void L() { }`, and its fix also gives the list its own line.
- The formatter moves every label and every first statement but a `;`, and its output is stable on a second pass (`scripts/format.sh --force`, twice). This holds inside interpolations of `$"`, `$@"`, `$"""` on one line, and multi-line `$"""` strings, behind `/* c */`, and with a label whose comment trails the code in front of it. So neither rule reports formatter output, and FC-013 and FC-014 do not apply. The one place where a `{` stays behind a comment is the line below the label (FMT-BREAK-103, second bullet), which RH5123-001 does not report.
- Analyzer-clean code the formatter still changes: `; break;` on a line below the label, under answer A of question 2 of `02-spec-author.md`. That is the rule's own gap, closed once the RH3102 fix has run, so no follow-up.
- Severity: optional layout rules, as the issue says. No corpus file holds the shapes.

## Mechanism and candidates

_N/A._ (new rules)

## Breaking inputs

No test for RH5122 or RH5123 exists, so "none found" holds for every cell of the two rules; only the others name a test. Dispatch types: `SwitchLabelSyntax` (`CaseSwitchLabelSyntax`, `CasePatternSwitchLabelSyntax`, `DefaultSwitchLabelSyntax`) and the first `StatementSyntax` of a `SwitchSectionSyntax`.

Classes that reach the change: FC-002, FC-003, FC-007, FC-008, FC-009, FC-010 (CRLF), FC-013, FC-015, FC-016, FC-019, FC-020, FC-021, FC-022, FC-026, FC-027, FC-031, FC-046.

**Fix All order (FC-008).** Nested switches on one line; compiles, and RH5403, RH5405, and RH5417 report nothing, so RH5122-007 withholds nothing:

```csharp
class C
{
    int M(int x, int y)
    {
        switch (x) { case 1: switch (y) { case 2: return 2; } break; }

        return 0;
    }
}
```

By RH5122-004, `case 2:` goes to column 16 when `case 1:` has moved first, because its `{` then stands on the line of `case 1:`, and to column 12 when it is fixed alone first. So the sentence in the `Why:` of RH5122-004, "Each moved label then starts its line in the column the next one takes, so the order in which the fixes run does not matter", holds only for the labels of one `switch`. SHARED-FIX-002 asks for the result of document order: a Fix All that computes every edit on the original text fails here. The same holds for RH5123 (`case 1: switch (y) {` with sections inside). Needed: Fix All on this input for RH5122, then for RH5123 on the result; and the single fix on `case 2:`.

**Trivia in a gap** (gap in front of the label; gap between the last label's colon and the statement):

| Cell | Expected |
|---|---|
| no whitespace, `case 1:case 2:` / `case 1:A();`; several spaces | reported, fixed |
| `/* c */` and `/** c */` on the line, each in ordinary code and in a multi-line `$"""` hole | reported, no fix (RH5122-005, RH5123-005) |
| `/* c⏎d */` in the gap | not reported |
| `// c⏎`; a comment on a line of its own; `#pragma` or `#if`/`#endif` with disabled text between the two | not reported |
| `/* c */` in front of the closest label that starts its line, or behind the moved code on its line | SHARED-FIX-017 decides the second; the first is no label that starts its line (RH5122-004), so the next one above counts |
| `#if X` ⏎ `case 7: A(); …` ⏎ `#endif` (disabled) between two sections | disabled text not reported, labels around it fixed |

**Parents and position:**

- Label behind: `{`; each of the three label kinds; the end of `return`, `throw`, `goto case`, `continue`, `break`, a block `}`, `else { }`, `try`/`finally`, `while (b) ;`, a local function; an empty statement (no fix); a label statement with an empty body, `return 1; L: ; case 3:` (fix offered: the `;` belongs to `L:`).
- First statement: block on one line and on several; `if`, loop, `switch`, labeled statement `L: A();` (only the gap in front of `L` changes), local function with and without an attribute list, declaration with a multi-line raw string (content unchanged), `;` alone, `; ;`, `; A();`, `while (b) ;`.
- Switch: at method level, top-level statement, lambda body, inside each interpolation form, nested in a section, body of `if`/`else`/`while` on and below the header line, in one-line `{ }` of `while`, `try`, a method, and a lambda.
- Column: closest label in the brace's column, one level below, and in an odd column; label of a nested `switch` in between; `{` behind other code; no label at a line start; `{` on a line that begins inside a string with a tab (SHARED-FIX-016).

**Picking first and last:** sections with one, two, and three labels and with one, two, and three statements; for RH5123-006, the first label behind other code against a later one behind other code.

**Cost (FC-046):** `switch (x) { case 1: case 2: … }` with thousands of labels on one line, where the search for a label that starts its line walks back over every label for each diagnostic; and deep nesting. The matrix asks for no quadratic growth.

**Siblings of question 1:** see *Output questions*. Existing tests that run a fix over a label behind code on the line: none found for RH5011, RH5405, RH5406, or RH5407.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must change: two new rules |
| Code fixes | must change: two new ones with Fix All in document order; RH5011, RH5405, RH5406, RH5407 as question 1 is answered |
| Formatter | must stay |
| `Reihitsu.Core` | must stay; it already decides the line of a token, whether a token starts its line (`SyntaxTokenPositionUtilities`), and the C# 10 interpolation (`StringInterpolationUtilities`) |
| `ReportedSingleLineCodeUtilities` | gains a third consumer; its summaries name RH5120 and RH5121 only (FC-031) |
| `GetMovedStatementIndentation` | must stay; already gives the column of a section's first statement |
| Rule docs | must change: two pages, package README |
| Specs | as drafted, plus the answer to question 1 |

## Refuse option

- **No fix, or no rule:** the maintainer already chose both rules with a fix. The draft's guards (RH5122-005, RH5122-007, RH5123-005, RH5123-006) are cheap checks and add no mechanism.
- **Question 1:** withholding the other fixes is option C there. The class is rare, since RH5122 reports every member.
- **Declaring a shape unsupported:** checked for a comment between a section's last label and the code behind it on the same line, and for the same gap in front of a label. It is no option here: the two new fixes format no node, so the precheck would not withhold them and RH5122-005 and RH5123-005 would stay, and the line-break phase has no branch of its own for the gap (`LineBreakBlockRewriter.VisitSwitchSection` runs the general helpers). It would delete nothing.

## Output questions

**1 · `shape` · Replaces question 1 of `02-spec-author.md` · RH5011 · break-Statement should be followed by a blank line; RH5405 · Braces must not be omitted; RH5406 · Braces must not be omitted from multi-line child statements; RH5407 · Use braces consistently — the column their fixes give a label behind the code they correct**

These four are all fixes that put such a label on a new line; every other fix leaves it where it is.

Input:
```csharp
switch (x)
{
    case 1:
        A();
        break; case 2:
        if (b) return 1; else return 2; case 3:
        return 3;
}
switch (x) { case 1: break; case 2: break; }
```

Before (`main`), after the RH5011 and the RH5405 fixes: the label goes under the line of the `break`, or under the new `}`. RH5204 then reports such a label, and its fix moves it. RH5406 and RH5407 write what RH5405 writes.
```csharp
switch (x)
{
    case 1:
        A();
        break;

        case 2:
        if (b)
        {
            return 1;
        } else
        {
            return 2;
        }
        case 3:
        return 3;
}
switch (x) { case 1: break;

case 2: break; }
```

After, A (recommended): the label goes where the fix of the new label rule puts it:
```csharp
switch (x)
{
    case 1:
        A();
        break;

    case 2:
        if (b)
        {
            return 1;
        } else
        {
            return 2;
        }
    case 3:
        return 3;
}
switch (x) { case 1: break;

    case 2: break; }
```

After, B: only the RH5011 fix does so; with the other three, `case 3:` stays under the `}` as today:
```csharp
        } else
        {
            return 2;
        }
        case 3:
        return 3;
```

After, C: none of the four fixes is offered while a label stands behind the code on its line; once the fix of the new label rule has moved the label, they are offered:
```csharp
switch (x)
{
    case 1:
        A();
        {|RH5011:break|}; {|RH5122:case 2:|}
        if (b) {|RH5405:return 1;|} else {|RH5405:return 2;|} {|RH5122:case 3:|}
        return 3;
}
```
(The `if` of `return 1;` keeps its fix, as no label follows that body.)

After, D: all four unchanged from today.

Why A: the new label rule reports the same label, so its place would otherwise depend on which fix runs first, and the next label would be lined up with the misplaced one.

Facts for the lead, not for the question: observed with `scripts/apply-fix.sh RH5011|RH5405|RH5406|RH5407`, `fixed`, LF. RH5406 was run on a multi-line `else` body with `case 3:` behind it, RH5407 on `else return 2; case 2:` behind a braced `if`. For RH5405 to RH5407 today's column is demanded by SHARED-BRACE-002 ("Any other code … in the column of the closing brace"), whose examples show only a statement and whose `Why:` says such code "goes onto the line the formatter gives it", which for a label is another column. An answer A limited to RH5011 would therefore contradict its own reason three rules further on. A changes SHARED-BRACE-002 and one line-writing place for all three (`StatementBracesCodeFixProviderBase`), and RH5011 as `02-spec-author.md` states, including the switch with no label at a line start. C drops the label branch of the RH5011 fix instead.

**2 · RH5123 — a statement behind a stray `;` below the label**: question 2 of `02-spec-author.md` stands as written, recommendation A included. It has to be asked: of the two reasons behind answer 3A, "the formatter moves both" leads to B and "RH5103 looks past an empty statement in the same way" to A.

## Internal choices

- RH5122-004, `Why:`: limit the sentence about the order of the fixes to the labels of one `switch`, and let the nested input above be a Fix All example or test. Recommended; the output follows from RH5122-004 and SHARED-FIX-002.
- Boundaries stated as lists: none needs restating. The three positions of RH5122-001 are complete and stated by the line of the token in front. The list RH5122-007 takes from RH5120-008 covers one-line types and members too: a `switch` stands in a body, and RH5417 reports that body when the type or member is on one line. RH5123-006 covers that class without a guard of its own: the gap in front of the statement lies in the same block as the section's first label, so a label that starts its line already splits the block.
- RH5122-005 withholds the fix behind `return 1; ;` although moving the label there would be safe. Keep it: it follows the batch's text, and RH3102 reports every member.
- RH5513 and RH5123 both report `case 6: [Obsolete] void L() { }`. Keep both, as RH5103 and RH5513 do.
- The sentence "nor does any existing diagnostic or code fix" in *What* of the change doc is true only under answer D of question 1.

## Issue goals

- Goal (b), "a label on the line of the previous label of the same section": widened by answer 2A to all three positions. Visible and answered.
- "One rule": two rules by answer 1A. Visible and answered.
- Nothing to drop; the purpose is met, so `Closes`.

## Architecture findings

- **The column of a `case` or `default` label that a fix moves onto a new line** is decided by three components: the RH5122 fix (RH5122-004), the RH5011 fix (the indentation of the `break` line), and `StatementBracesCodeFixProviderBase` for RH5405 to RH5407 (the column of the closing brace, SHARED-BRACE-002). They disagree on the input of question 1. The disagreement with the RH5122 fix starts with this change. The answer decides it: under A one statement serves all, under C only the RH5122 fix moves labels; B and D leave it.

## Follow-up candidates

- The RH5011 fix is offered inside a block that another rule reports for standing on one line and ends that report: `while (b) { switch (x) { case 1: break; case 2: break; } }` becomes two lines split behind the first `break;` (`scripts/apply-fix.sh RH5011`), and RH5403 no longer reports the block. Damages no code; no corpus hit. Answer C of question 1 would remove the label case.
