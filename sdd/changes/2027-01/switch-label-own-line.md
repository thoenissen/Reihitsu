# New rules report a switch label and the first statement of a switch section that share a line with the code in front

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH5122-001 to RH5122-007 (new spec `analyzer/RH5122.md`), RH5123-001 to RH5123-007 (new spec `analyzer/RH5123.md`), RH5011-010 (new: the column of a label behind the `break`), RH5011-006 (clarified: a comment in front of a label withholds the fix too, as before), SHARED-BRACE-002 (changed: the column of a label behind the wrapped body), SHARED-BRACE-003 (changed: a label behind the body whose column another fix can change withholds the fix), SHARED-STMT-007 (changed: the RH5123 fix uses its column; its reason names RH5122), SHARED-FIX-007 (changed: names where the results of the two new fixes, and the column of a label that a fix moves without laying out its `switch` statement, differ from formatting the document), non-goals of RH5103 (pointers) |

## What

- **RH5122, a new rule** (*Switch labels must start on their own line*; Layout, warning, on by default), reports a `case` or `default` label on the line of the code in front of it: the `{` of the `switch` statement, another label, or a statement. Its fix moves the label under the closest label above that starts its line, and otherwise one level below the line of the `{`.
- **RH5123, a new rule** (*The first statement of a switch section must start on its own line*; Layout, warning, on by default), reports the first statement of a switch section, a block included, on the line of its label. Its fix moves only the line on which the statement starts.
- Both fixes are withheld where a comment or a stray `;` stands in the gap they rewrite. The RH5122 fix is also withheld inside code that another rule reports for standing on one line, and the RH5123 fix while the label of the section does not start its line.
- **The fixes of RH5011, RH5405, RH5406, and RH5407** give a label behind the code they correct the column the RH5122 fix gives it. These four are all the existing fixes that move a label onto a new line without laying out its `switch` statement. A fix that lays out the whole `switch` statement through the formatter, as part of the construct it corrects, keeps the formatter's column for its labels.
- **The fixes of RH5405, RH5406, and RH5407 are withheld** for a body with a label behind it whose column another fix can change: no label in front of it in its `switch` statement starts its line, and the line of the `{` of that statement starts with neither its `switch` keyword nor that `{`.

The output of the formatter does not change, nor does any existing diagnostic. Apart from that one class, neither does when an existing fix is offered.

## Why

The formatter gives every label and the first statement of every section a line of their own (FMT-BREAK-033, FMT-BREAK-034, FMT-BREAK-035), but no rule reported either, so a project that uses only the analyzers got no diagnostic and no fix. RH5103 reports a statement behind another statement; a label is no statement, and the first statement of a section has none in front of it. Both are constructs no rule names, so they get rules of their own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Four existing fixes also move a label that the new rule reports, because it stands behind the code they correct, to the column of the `break` line or of the new closing brace. Without a change, the place of the label would depend on which fix runs first.

## Visible output changes

The snippets stand in a method body. A mark shows the reported span.

1. RH5122 — every label behind other code is reported:

   ```csharp
   // input; before: no label is reported
   switch (x) { case 1: case 2:
           A();
           return 1; case 3:
           A();
           break; case 4:
           return 4;
   }
   ```

   ```csharp
   // after
   switch (x) { {|RH5122:case 1:|} {|RH5122:case 2:|}
           A();
           return 1; {|RH5122:case 3:|}
           A();
           break; {|RH5122:case 4:|}
           return 4;
   }
   ```

2. RH5122 code fix — the label goes under the closest label above that starts its line, and otherwise one level below the line of the `{`. Nothing else moves:

   ```csharp
   // input; before: no fix moves these labels
   switch (x)
   {
       case 1: case 2:
           return 1; case 3:
           return 3;
   }
   switch (x)
   {
   case 1: case 2:
       return 1; case 3:
       return 3;
   }
   switch (x) { case 1: case 2:
           return 1;
   }
   ```

   ```csharp
   // after
   switch (x)
   {
       case 1:
       case 2:
           return 1;
       case 3:
           return 3;
   }
   switch (x)
   {
   case 1:
   case 2:
       return 1;
   case 3:
       return 3;
   }
   switch (x) {
       case 1:
       case 2:
           return 1;
   }
   ```

3. RH5123 — the first statement on the line of its label is reported, a block included, and so is a statement behind a stray `;` on that line. A statement behind a stray `;` on a line below the label is not reported, and neither is a `;` that is itself the first statement:

   ```csharp
   // input; before: not reported for the line it starts on
   switch (x)
   {
       case 1: {
           return 1;
       }
       case 2: { return 2; }
       case 3: ; break;
       case 4: ;
           break;
       case 5: A(); break;
       case 6:
           ; break;
   }
   ```

   ```csharp
   // after
   switch (x)
   {
       case 1: {|RH5123:{
           return 1;
       }|}
       case 2: {|RH5123:{ return 2; }|}
       case 3: ; {|RH5123:break;|}
       case 4: ;
           break;
       case 5: {|RH5123:A();|} break;
       case 6:
           ; break;
   }
   ```

4. RH5123 code fix — only the line on which the statement starts moves, one level below the label:

   ```csharp
   // input; before: no fix moves a first statement
   switch (x)
   {
       case 1: A(); break;
       case 2: if (b)
           {
               A();
           }
           break;
       case 3: {
           A();
           break;
       }
       case 4: B(1,
                 2);
           break;
   }
   ```

   ```csharp
   // after
   switch (x)
   {
       case 1:
           A(); break;
       case 2:
           if (b)
           {
               A();
           }
           break;
       case 3:
           {
           A();
           break;
       }
       case 4:
           B(1,
                 2);
           break;
   }
   ```

   RH5103 reports the `break;` of `case 1`, RH5204 the later lines of the block of `case 3`, and RH5203 the `2`, each with a fix.

5. Both rules — reported, and no fix offered, behind a comment or a stray `;`:

   ```csharp
   // before: neither the labels nor the first statements are reported
   switch (x)
   {
       case 1: /* c */ {|RH5122:case 2:|}
           return 1; ; {|RH5122:case 3:|}
           return 3;
       case 4: /* c */ {|RH5123:break;|}
       case 5: ; {|RH5123:break;|}
   }
   ```

6. Both rules — reported, and no fix offered yet, where another fix has to run first. For RH5122, that is the fix of RH5403, RH5405, or RH5417 for the code around the `switch`; for RH5123, it is the RH5122 fix for the section's first label:

   ```csharp
   // before: neither the labels nor the first statements are reported
   while (b) { switch (x) { {|RH5122:case 1:|} {|RH5123:return 1;|} } }
   switch (x)
   {
       case 1:
           return 1; {|RH5122:case 2:|} {|RH5123:return 2;|}
   }
   ```

   In the second `switch`, the RH5122 fix is offered; once it has run, the RH5123 fix is offered too.

7. Both rules — nothing is reported inside an interpolation of a string that is not verbatim when the code is compiled with C# 10 or earlier, where such an interpolation cannot hold a line break:

   ```csharp
   var s = $"a {F(() => { switch (x) { case 1: return 1; } return 0; })} b";
   ```

8. Rule pages — `documentation/rules/RH5122.md` and `documentation/rules/RH5123.md` are new.

9. Texts — each new rule has one text that is both its title and its message, and a title for its code fix. Before, there were none:

   ```text
   RH5122, title and message: Switch labels must start on their own line
   RH5122, code fix:          Move switch label to a new line
   RH5123, title and message: The first statement of a switch section must start on its own line
   RH5123, code fix:          Move statement to a new line
   ```

10. RH5011 code fix, and the code fixes of RH5405, RH5406, and RH5407 — a label behind the code they correct goes where the RH5122 fix puts it:

    ```csharp
    // input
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

    ```csharp
    // before, after the RH5011 and the RH5405 fixes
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

    ```csharp
    // after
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

    The RH5406 and RH5407 fixes write what the RH5405 fix writes. Other code behind a wrapped body, such as a statement, keeps the column of the closing brace.

11. RH5405, RH5406, and RH5407 code fixes — withheld for a body with a label behind it that would take its column from a line another fix can change:

    ```csharp
    // input; the fix for `return 2;`, which moves `case 6:`, was offered before and is withheld now
    if (a) return 1; switch (x) { case 5:
            if (b) return 4;
            else return 2; case 6:
            return 3;
    }
    ```

    The body is still reported, and the fixes for `return 1;` and `return 4;` stay. Once the RH5122 fix has put `case 5:` or `case 6:` on a line of its own, the fix for `return 2;` is offered.

## Decisions

### Two rules with these texts

The maintainer decided that the label and the first statement get a rule each, both Layout, warning, and on by default, with the texts of item 9. They are different constructs, and a project that likes `case 1: return 1;` can turn off that half only.

### RH5122 reports every label behind other code

The maintainer decided that a label is reported behind the `{` of the `switch`, behind a label, and behind a statement. A `switch` is read by its labels at the left margin, the formatter moves all of them, and no rule names the first or the third position.

### RH5123 reports blocks, and a statement behind a stray `;`

The maintainer decided that a block is reported like every other statement, and that a statement behind a stray `;` on the label's line is reported without a fix while the `;` stands there. On a line below the label, a statement behind a stray `;` is not reported, which the maintainer decided as well: it shares no line with the label, RH5103 does not report `; break;` at the start of a block either, and once the `;` is removed, the statement starts its line. A `;` that is itself the first statement is not reported: RH3102 reports it, and the formatter leaves it there.

### The RH5123 fix moves only the line on which the statement starts

The maintainer decided that the later lines of the statement stay as written. The RH5103 fix treats every later statement of the section in the same way, and the lines left behind have fixes of their own.

### The column of a moved label

The maintainer decided that a label goes under the closest label above that starts its line, and one level below the line of the `{` when there is none: the labels of one `switch` stay in line with each other.

For nested `switch` statements on one line, the column of an inner label depends on whether the outer one has moved. The Fix All of RH5122 and of RH5011 gives the result of document order (SHARED-FIX-002); the fixes of RH5405, RH5406, and RH5407 are withheld where their result would depend on that order (below).

### The fixes of RH5011, RH5405, RH5406, and RH5407 use the same column

The maintainer decided that a label these fixes move goes where the RH5122 fix puts it. RH5122 reports the same label, so its place would otherwise depend on which fix runs first, and the next label would be lined up with the misplaced one. RH5122-004 is the one statement of the column.

These four rules are the complete list of the existing fixes that move a label without laying out its `switch` statement. Other fixes put labels on new lines too, because they lay out the whole `switch` statement through the formatter with the construct they correct: for example, the RH5301 fix does for a `switch` in a lambda inside an object initializer, the RH5205 fix for one in a statement lambda, and the RH3208 fix for one in an expression-bodied local function. Their results do not change. The labels stand in line with the rest of the statement there, and the RH5122 fix has nothing left to move.

### The brace fixes are withheld where another fix can change the label's column

The line of the `{` gives a label its column only where no label in front of it starts its line. Where something other than the `switch` keyword or the `{` starts that line, the fix for another body can break the line in front of the `{`, so the column would depend on which fix runs first. Applying the fixes one after another would settle it, but the cost grows with the square of the number of bodies, and every document without such a label would pay it. RH5122 reports every such label, so the class is rare (`sdd/policy.md`, *Code-fix coverage*), and the check reads the start of one line.

### A comment or a stray `;` withholds both fixes

The maintainer decided that the diagnostic stays there without a fix. The author decides what a comment belongs to, and a stray `;` is to be removed.

### Where another fix runs first

A line break inside code that RH5403, RH5405, or RH5417 reports for standing on one line would end that report and take its fix away, so the RH5122 fix is withheld there, as the RH5120 and RH5121 fixes are (RH5120-008). The RH5123 fix takes its column from the line of the section's first label, so it is withheld until that label starts its line. Another rule reports every member of both classes, so they are rare.

## Alternatives considered

- **Widening RH5103** — rejected: a label is a different construct.
- **One rule for both constructs** — rejected: neither half could be turned off alone.
- **No rule, only the formatter** — rejected: a project without the formatter gets no diagnostic.
- **RH5122 reports only a label behind another label** — rejected: the label behind a statement is as easily overlooked, and no rule names it.
- **RH5123 leaves out blocks** — rejected: the formatter moves them as well.
- **The RH5123 fix lays out a statement whose later lines do not fit** — rejected: it changes more than the diagnostic names, and the fixes that exist correct those lines.
- **A moved label always goes one level below the line of the `{`** — rejected: it would leave the line of the labels around it.
- **The RH5123 fix is offered also while the label stands behind other code** — rejected: the statement would take the column of that code.
- **RH5123 reports every first statement behind other code, also behind a stray `;` below the label** — rejected: RH5103 is silent on the same code in a block, and removing the `;` corrects it.
- **Only the RH5011 fix takes the new column** — rejected: the reason holds for the brace fixes as well.
- **The four existing fixes are withheld while a label stands behind the code on its line** — rejected: the column is known, so the fixes can write it.
- **The brace fixes stay offered for every label, and their Fix All applies them one after another** — rejected: ordinary code would pay for a rare class.
- **The brace fixes are withheld only where the line of the `{` starts with code outside the `switch` statement** — rejected: a lambda in the governing expression can hold a body whose fix breaks that line too.
- **The four existing fixes stay as they are** — rejected: the place of the label would depend on which fix runs first.
