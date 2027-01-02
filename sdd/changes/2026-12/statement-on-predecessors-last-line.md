# RH5103 reports a statement on its predecessor's last line and checks top-level statements

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5103-001, RH5103-003 (changed); RH5103-004 (examples and `Why:` extended); RH5103-005 (example added, `Why:` corrected); SHARED-DIAG-010 (changed: names RH5103 as an exception); SHARED-STMT-007 (`Why:` corrected); FMT-BREAK-006, FMT-BREAK-007 (clarified) |

## What

RH5103 compares the line on which a statement starts with the line on which the statement before it ends. Until now, it compared the lines on which the two start, so a statement behind the last line of a wrapped call, a block, or a multi-line string was not reported.

RH5103 also checks the top-level statements of a file, as it checks the statements of a block. The code fix moves a reported top-level statement to the first column of a new line.

A statement is still compared only with the statements of its own list. The first statement of a switch section is not reported, also when it shares its line with the last statement of the previous section.

An empty statement between two statements does not separate them: the later one is reported, without a fix. RH5103 did this already for two statements that start on one line of a block or a switch section; it now holds in the new cases too.

The formatter does not change. It already splits top-level statements, and FMT-BREAK-006 now names them.

## Why

RH5103 asks for one statement per line. Both shapes are two statements on one line, so both are gaps inside the construct the rule names ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)). The formatter already writes every one of these statements on a line of its own, except where an empty statement stands between the two and FMT-BREAK-006 leaves it and its neighbours as written.

## Visible output changes

1. RH5103 — a statement behind a predecessor that spans several lines is reported, and the fix moves it to its own line:

   ```csharp
   // input
   class C
   {
       void N(int x)
       {
           M(1,
             2); M(3, 4);
           if (x > 0)
           {
           } M(5, 6);
           if (x > 1)
               M(7, 8); M(9, 10);
           switch (x)
           {
               case 1: M(11,
                         12); break;
           }
       }

       void M(int a, int b)
       {
       }
   }
   ```

   Before: not reported.

   ```csharp
   // after: M(3, 4);, M(5, 6);, M(9, 10);, and break; are reported, and the fixes give
   class C
   {
       void N(int x)
       {
           M(1,
             2);
           M(3, 4);
           if (x > 0)
           {
           }
           M(5, 6);
           if (x > 1)
               M(7, 8);
           M(9, 10);
           switch (x)
           {
               case 1: M(11,
                         12);
                   break;
           }
       }

       void M(int a, int b)
       {
       }
   }
   ```

2. RH5103 — a top-level statement is reported and fixed, also behind an indented one:

   ```csharp
   // input
   using System;

   Console.WriteLine("a"); Console.WriteLine("b");
     Console.WriteLine("c"); Console.WriteLine("d");
   ```

   Before: not reported.

   ```csharp
   // after: the statements that write "b" and "d" are reported, and the fixes give
   using System;

   Console.WriteLine("a");
   Console.WriteLine("b");
     Console.WriteLine("c");
   Console.WriteLine("d");
   ```

3. RH5103 — in the two new cases, the fix is withheld where it is withheld today: when something other than spaces stands in front of the statement (RH5103-004), and in a block whose `{` stands on the line on which the preceding statement starts (RH5103-005):

   ```csharp
   // input
   using System;

   Console.WriteLine("a"); /* c */ Console.WriteLine("b");
   Action f = () => { Console.WriteLine("{0}",
                                        1); Console.WriteLine("d"); };
   ```

   Before: not reported.

   After: the statements that write `"b"` and `"d"` are reported, and no code fix is offered.

4. RH5103 — an empty statement between the two is skipped in the new cases as well:

   ```csharp
   // input
   using System;

   Console.WriteLine("a"); ; Console.WriteLine("b");
   Console.WriteLine("{0}",
                     1); ; Console.WriteLine("c");
   ```

   Before: not reported.

   After: the statements that write `"b"` and `"c"` are reported, and no code fix is offered.

5. The rule page of RH5103, *Description*:

   ```text
   before: This rule checks whether sibling statements in a block or switch section start on the same line.
   after:  This rule reports a statement that starts on the line on which the statement before it ends. It checks the statements of a block, the statements of a switch section, and top-level statements.
   ```

## Decisions

### The predecessor's last line decides, and top-level statements are checked

Decided by the maintainer in thoenissen/Reihitsu#1116 (Q1 and Q3), under P11: a gap inside the construct a rule already names is that rule's own gap. This covers changes 1 and 2.

### A statement is compared only with the statements of its own switch section

Decided by the maintainer. In `case 4: break; case 5: M();`, `M();` is not reported. The label `case 5:` is what is out of place; the statement stands directly behind its own label, which the rule allows.

### An empty statement between two statements does not hide the later one

Decided by the maintainer, for blocks, switch sections, and top-level statements alike. In `M(); ; M();`, the second `M();` is reported, and no fix is offered. The two share the line whatever stands between them, and RH5103 already reported this in a block. The formatter leaves this line as written, so the diagnostic stays until the author removes the `;`, which RH3102 reports. Where an FMT-BLANK requirement asks for a blank line between the `;` and a neighbour, as in `M(); ; return 1;` in a block or a switch section, the formatter splits the two (FMT-BREAK-006), which clears the diagnostic. SHARED-DIAG-010 names RH5103 as an exception because of the lines the formatter keeps. In `L: ; M();` and `if (x) ; M();`, the `;` belongs to the statement in front, so `M();` is reported and fixed as before. This covers change 4.

### The rule page describes the new condition

Decided by the maintainer: the description takes the text of change 5. The rest of the page and the diagnostic's message stay as they are.

### A moved top-level statement takes the first column

The fix lays out the code it changes as the formatter does (SHARED-FIX-007), and top-level statements add no level (FMT-INDENT-002). The exception to SHARED-FIX-007 for moved statements covers only the statements of a block or a switch section (SHARED-STMT-007). RH5103-003 states the column, because no other fix moves a top-level statement.

### The withheld fixes keep their boundaries

RH5103-004 and RH5103-005 apply to the new diagnostics without a change. The reason for RH5103-004, that only the author can decide where a comment or a stray `;` goes, holds for a predecessor that spans lines and for top-level statements alike. RH5103-005 concerns blocks only. Its reason, the column below the line of the block's `{`, does not depend on where the preceding statement ends. Its `Why:` also said that RH5417 and RH5403 already report such a block; that holds only for blocks on one line, so it now says so: neither reports `() => { M(1,⏎ 2); M(3, 4); }`.

## Alternatives considered

- **Report the first statement of a section behind the previous section's last statement, without a fix** — rejected by the maintainer.
- **The same, with a fix that moves the statement behind its label** — rejected by the maintainer. It would leave `break; case 5:` on one line.
- **Report nothing behind an empty statement** — rejected by the maintainer. It would follow the formatter where that keeps the line (FMT-BREAK-006), but it would drop a diagnostic that RH5103 already reports in a block.
- **Keep the description on the rule page** — rejected by the maintainer: it would be wrong for both new cases.
- **Give a moved top-level statement the column of the statement in front of it** — rejected: it would pass on the error of an indented statement, and formatting the result would move it again.
- **A separate rule for top-level statements** — rejected by the maintainer's decision: they are statements, the construct RH5103 names.
