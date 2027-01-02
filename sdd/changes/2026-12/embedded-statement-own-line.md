# New rules report an embedded statement and an `else` that share a line with the code in front, and RH5403 reports an empty block on one line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5120-001 to RH5120-009 (new spec `analyzer/RH5120.md`), RH5121-001 to RH5121-007 (new spec `analyzer/RH5121.md`), FMT-PIPE-045 (new: the layout-only mode adds no braces when the target's embedded statement is a part, and lays that statement out where its later lines are not written from it), FMT-PIPE-035, FMT-STRUCT-001, FMT-STRUCT-004, and FMT-SWITCH-001 (point to it), FMT-BREAK-004 (clarified: an `else` behind a body without braces starts its own line, as the formatter writes it already), RH5403-001 (changed: an empty block is reported), RH5403-003 (examples added; an `else if` line written on one line and an `if` on a loop's line name the new diagnostics), FMT-BREAK-073 and FMT-BREAK-074 (clarified: a body that is a part in the layout-only mode; which rule reports the embedded statement), the reasons of FMT-STRUCT-001 and SHARED-BRACE-001 (clarified: no rule reports the missing braces of a body of a loop, `using`, `lock`, or `fixed`), SHARED-FIX-007 (changed: names where the results of the two new fixes differ from formatting the document), non-goals of RH5103, RH5402, and `shared/statement-braces.md` (pointers) |
| Depends on | [An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label](embedded-statement-lines.md), [The formatter braces the bodies of loops, `using`, `lock`, and `fixed`](brace-embedded-statements.md) |

## What

- **RH5120, a new rule** (*Embedded statements must start on their own line*; Layout, warning, on by default), reports the unbraced body of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement on the line on which its header ends. Its fix moves the body onto a line of its own, one level deeper than the statement it belongs to, and gives the `while` of a `do` its own line. It adds no braces anywhere.
- **RH5121, a new rule** (*An else must start on its own line*; Layout, warning, on by default), reports an `else` on the line of the closing brace in front of it. Its fix moves only the `else`, under that brace when the brace starts its line, and otherwise under its `if`.
- Both new fixes are withheld inside a block or a body that another rule reports for standing on one line, until that rule's fix has run.
- **RH5403** also reports an empty block on one line, for the statements it covers already.

The output of formatting a document does not change. The layout-only mode, which only code fixes use, adds no braces when its caller passes the target's embedded statement as a part.

## Why

For `while (b) if (x) { } else if (y) { M(b, y, x); }`, the only diagnostic was RH5403 on the last block, so no Fix All reached a readable layout (thoenissen/Reihitsu#2233). Three things share a line there: a loop's body with its header, an empty block with its `if`, and an `else` with the block in front of it. The formatter gives each its own line (FMT-BREAK-002, FMT-BREAK-004, FMT-BREAK-073), but a project that uses only the analyzers got no report.

The empty block is a form of the construct RH5403 names, so that rule is widened. The other two are constructs no rule names, so each gets a rule of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

This changes one statement of the two docs this one depends on: that no rule reports an embedded statement on its owner's line. Their decision that no rule asks for the missing braces of these bodies stands.

## Visible output changes

The snippets stand in a method body. A mark shows the reported span.

1. RH5120 — the bodies of the seven statements are reported; those of `if` and `else` stay with RH5405 alone, and a body that is only `;` stays with RH3102 alone:

   ```csharp
   // input; before: only RH5405 on the two bodies of the if statement, and RH3102 on the last ;
   while (a) c--;
   for (;;) c--;
   foreach (var x in xs) c += x;
   lock (this) c--;
   using (var s = new MemoryStream()) using (var t = new MemoryStream()) c--;
   fixed (int* p = xs) c--;
   do c--; while (a);
   if (a) c++; else c--;
   while (c++ < 5) ;
   ```

   ```csharp
   // after
   while (a) {|RH5120:c--;|}
   for (;;) {|RH5120:c--;|}
   foreach (var x in xs) {|RH5120:c += x;|}
   lock (this) {|RH5120:c--;|}
   using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream()) {|RH5120:c--;|}|}
   fixed (int* p = xs) {|RH5120:c--;|}
   do {|RH5120:c--;|} while (a);
   if (a) {|RH5405:c++;|} else {|RH5405:c--;|}
   while (c++ < 5) {|RH3102:;|}
   ```

2. RH5120 code fix — the body moves one level deeper and keeps its own code:

   ```csharp
   // input; before: no fix moves either body
   while (a) if (c > 0) { c--; }
   do c--; while (a);
   ```

   ```csharp
   // after
   while (a)
       if (c > 0) { c--; }
   do
       c--;
   while (a);
   ```

   Formatting the document afterwards adds the braces, as it does for every such body.

3. RH5120 code fix — a body whose later lines are written from the statement it belongs to, or from the start of that statement's line, cannot move as one piece, and one whose own line breaks the formatter moves cannot keep them. Such a body is laid out like formatted code, without new braces around it or inside it:

   ```csharp
   // input; before: no diagnostic about the line the inner statement starts on
   using (var s = new MemoryStream()) using (var t = new MemoryStream())
   {
       c--;
   }
   while (a) N(c,
       c);
   while (a) if (c > 0)
       {
           c--;
       }
   while (c > 0) Array.ForEach(xs, x =>
   {
       c--;
   });
   foreach (var x in xs) if (x > 0)
       c--;
   while (a) while (b) N(c,
       c);
   foreach (var x in xs) switch (x)
   {
       case 1:
           c--;
           c++;
           break;
   }
   while (a) if (b) c++; else N(c,
       c);
   while (a) Run(() =>
   {
       int G() => 1;
       c = G();
   });
   do c--; while (c > F(() =>
   {
       if (a) return 1;
       return 2;
   }));
   ```

   ```csharp
   // after
   using (var s = new MemoryStream())
       using (var t = new MemoryStream())
       {
           c--;
       }
   while (a)
       N(c,
         c);
   while (a)
       if (c > 0)
       {
           c--;
       }
   while (c > 0)
       Array.ForEach(xs,
                     x =>
                     {
                         c--;
                     });
   foreach (var x in xs)
       if (x > 0)
           c--;
   while (a)
       while (b)
           N(c,
             c);
   foreach (var x in xs)
       switch (x)
       {
           case 1:
               c--;
               c++;
               break;
       }
   while (a)
       if (b) c++;
       else N(c,
              c);
   while (a)
       Run(() =>
           {
               int G() => 1;
               c = G();
           });
   do
       c--;
   while (c > F(() =>
                {
                    if (a) return 1;

                    return 2;
                }));
   ```

   Whether a body is laid out does not depend on the statement it belongs to. Its later lines are not written from the body itself when one of them starts left of the body's first token, or when the leftmost one starts one or two levels right of the owner or of its line, unless the body itself starts a whole number of levels away from there:

   ```csharp
   // input; before: no diagnostic about the line the inner statement starts on
   do if (b)
   {
       c--;
   } while (a);
   do N(c,
       c); while (a);
   do if (b)
       {
           c--;
       } while (a);
   do if (b)
           c--; while (a);
   for(;;) if (b)
       {
           c--;
       }
   while (a) N(c,
           c);
   ```

   ```csharp
   // after
   do
       if (b)
       {
           c--;
       }
   while (a);
   do
       N(c,
         c);
   while (a);
   do
       if (b)
       {
           c--;
       }
   while (a);
   do
       if (b)
           c--;
   while (a);
   for(;;)
       if (b)
       {
           c--;
       }
   while (a)
       N(c,
         c);
   ```

   On the other side, a body whose later lines are written from its own first token keeps its code and moves as one piece, here with the spacing of `c  --;`:

   ```csharp
   // input; before: no diagnostic about the line the inner statement starts on
   do if (b)
      {
          c  --;
      } while (a);
   while (a) if (b)
             {
                 c  --;
             }
   ```

   ```csharp
   // after
   do
       if (b)
       {
           c  --;
       }
   while (a);
   while (a)
       if (b)
       {
           c  --;
       }
   ```

   A later line can fit both: under `do Push(c+1,`, the column of `c+1` is also two levels right of the `do`. Such a body is laid out, so `c+1` becomes `c + 1`. The same body of a `while`, and a shorter call behind a `do`, keep their code:

   ```csharp
   // input; before: no diagnostic about the line the inner statement starts on
   do Push(c+1,
           c); while (a);
   do N(c+1,
        c); while (a);
   while (a) Push(c+1,
                  c);
   ```

   ```csharp
   // after
   do
       Push(c + 1,
            c);
   while (a);
   do
       N(c+1,
         c);
   while (a);
   while (a)
       Push(c+1,
            c);
   ```

4. RH5403 — an empty block on one line, whichever line it stands on, is reported and laid out. A block that holds only a comment is reported without a fix, as a block with a comment and a statement is today. The blocks of `try` and `finally` stay unreported:

   ```csharp
   // input; before: not reported
   while (a) { }
   if (a) { } else { }
   if (a)
   { }
   while (a) { /* wait */ }
   try { } finally { }
   ```

   ```csharp
   // after: reported
   while (a) {|RH5403:{|} }
   if (a) {|RH5403:{|} } else {|RH5403:{|} }
   if (a)
   {|RH5403:{|} }
   while (a) {|RH5403:{|} /* wait */ }
   try { } finally { }
   ```

   ```csharp
   // after: fixed
   while (a)
   {
   }
   if (a)
   {
   }
   else
   {
   }
   if (a)
   {
   }
   while (a) { /* wait */ }
   try { } finally { }
   ```

5. RH5121 — an `else` on the line of the closing brace in front of it is reported, and the fix moves only the `else`; the `{` behind it keeps its RH5402 diagnostic. `catch`, `finally`, the `while` of a `do`, and an `else` behind a body without braces stay unreported, the last also when that body is a loop that ends in a closing brace:

   ```csharp
   // input; before: only RH5402 on the last {
   if (a)
   {
       c++;
   } else if (b)
   {
       c--;
   } else {
       c = 0;
   }
   ```

   ```csharp
   // after: reported
   if (a)
   {
       c++;
   } {|RH5121:else|} if (b)
   {
       c--;
   } {|RH5121:else|} {
       c = 0;
   }
   ```

   ```csharp
   // after: fixed
   if (a)
   {
       c++;
   }
   else if (b)
   {
       c--;
   }
   else {
       c = 0;
   }
   ```

   The fixes of RH5402, RH5405, RH5406, and RH5407 leave an `else` behind a closing brace where it stands, as before. RH5121 now reports it there.

6. RH5121 code fix — behind a block on one line, the `else` goes under its `if`, also when the `if` does not start its line; behind a closing brace that starts its line, it goes under that brace:

   ```csharp
   // input; before: no `else` is reported
   while (b) if (a) { c++; } else { c--; }
   c++; if (a) { c++; } else { c--; }
   if (a) { c++; } else { c--; }
   while (b) if (a)
   {
       c++;
   } else
   {
       c--;
   }
   if (a)
       {
           c++;
       } else
       {
           c--;
       }
   ```

   ```csharp
   // after
   while (b) if (a) { c++; }
             else { c--; }
   c++; if (a) { c++; }
        else { c--; }
   if (a) { c++; }
   else { c--; }
   while (b) if (a)
   {
       c++;
   }
   else
   {
       c--;
   }
   if (a)
       {
           c++;
       }
       else
       {
           c--;
       }
   ```

7. RH5121 code fix — the later lines of a wrapped condition stay as written; RH5302 then reports the condition, and its fix puts `&&` under `b`:

   ```csharp
   // input; before: not reported
   if (a)
   {
       c++;
   } else if (b
              && c > 0)
   {
       c--;
   }
   ```

   ```csharp
   // after
   if (a)
   {
       c++;
   }
   else if (b
              && c > 0)
   {
       c--;
   }
   ```

8. RH5120 and RH5121 — both are reported, but no fix is offered, inside a block that RH5403 or RH5417 reports for standing on one line, and inside a body of an `if` or `else` that RH5405 reports on the line of its header. Once the fix of that rule has run, theirs is offered:

   ```csharp
   // reported, no fix
   if (a) while (b) {|RH5120:c--;|}
   while (a) { while (b) {|RH5120:c--;|} }
   while (a) { if (b) { c++; } {|RH5121:else|} { c--; } }
   ```

9. The rules together — the Fix All of RH5120, RH5121, RH5403, and RH5204, applied in any order until none of them reports anything, gives the layout the issue asks for:

   ```csharp
   // input; before: only RH5403 on the last block
   while (b) if (x) { } else if (y) { M(b, y, x); }
   ```

   ```csharp
   // after
   while (b)
       if (x)
       {
       }
       else if (y)
       {
           M(b, y, x);
       }
   ```

10. Rule pages — `documentation/rules/RH5120.md` and `documentation/rules/RH5121.md` are new, and `documentation/rules/RH5403.md` says that an empty block is reported.

11. Texts — each new rule has one text that is both its title and its message, and a title for its code fix. Before, there were none:

    ```text
    RH5120, title and message: Embedded statements must start on their own line
    RH5120, code fix:          Move embedded statement to a new line
    RH5121, title and message: An else must start on its own line
    RH5121, code fix:          Move else to a new line
    ```

    RH5403 keeps its title, its message, and the title of its code fix, although it now also reports empty blocks.

## Decisions

### RH5120 names seven statements

The maintainer decided that an embedded statement on its owner's header line gets a new rule, and that the rule covers the bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, a complete list. The bodies of `if` and `else` stay with RH5405, whose fix already gives them a line of their own.

### The RH5120 fix adds no braces

The maintainer decided that the fix moves the statement one level deeper, adds no braces, and gives the `while` of a `do` its own line. It changes only what the diagnostic is about; formatting the document adds the braces afterwards. The maintainer decided further that it adds none anywhere, inside the moved statement neither: not around the body of an `if`, an `else`, a loop, `using`, `lock`, or `fixed`, and not in a switch section. The missing braces of an `if` have a warning and a fix of their own. For the same reason, an expression-bodied local function, which RH3208 reports, gets no block body, and no braces are added in the header or in the condition of a `do` either.

### A body that cannot keep its lines is laid out like formatted code

The maintainer decided that every reported statement gets the RH5120 fix; where its later lines cannot move along, it is laid out like formatted code, without new braces. Without a fix there, the fixes for the braces and the indentation could leave the loop from the issue with a diagnostic that has no fix. The layout-only mode of the formatter leaves out the braces (FMT-PIPE-045).

The maintainer decided that this holds for the body of a `do` as for that of a `while`: with braces in the column of the `do`, and with a wrapped argument or braces one level deeper, it is laid out like formatted code, and with its later lines already aligned with its own first token, it moves as one piece. The reason is that the same body gets the same layout under every statement the rule covers. So the columns of the later lines against the body decide, not the place they would land in (RH5120-009). By the same reason, a body under a short header, such as `for(;;)`, with lines left of its first token is laid out, which the general condition of the layout-only mode (FMT-PIPE-035) alone would keep, because the lines still land right of the owner's line or in its column.

The maintainer decided further that a body is also laid out when its later lines are aligned inside it in a column that is one or two levels right of its owner as well, as in `do Push(c+1,` with `c` under `c+1`. The lines stand in the same place either way, and keeping the code would need a special case only for the spacing.

### A body that is only `;` is not reported by RH5120

The maintainer decided this: RH3102 reports the `;`, which is to be replaced.

### RH5403 reports the empty block

The maintainer decided that RH5403 reports an empty block on one line for the statements it covers, whichever line the block stands on, that `try` and `finally` stay unreported, and that a block holding a comment gets no fix.

### RH5121 names the `else` only

The maintainer decided that a new rule reports an `else`, with or without an `if` behind it, on the line of the closing brace in front of it, and that its fix moves only the `else`. `catch`, `finally`, the `while` of a `do`, and an `else` behind a body without braces stay unreported. That holds also for an `else` behind the closing brace of a loop that is the unbraced body of the `if`. Of a wrapped condition behind the `else`, only the line of the `else` moves; RH5302 reports the rest.

### The RH5403 fix keeps an `if` on its loop's line

The maintainer decided that the result of the RH5403 fix for `while (a) if (c > 0) { c--; }`, with the `if` on the `while` line and the braces under the `if`, stays. The RH5120 fix moves the `if` with its braces from there.

### The RH5120 fix goes through the formatter's layout-only mode

The maintainer decided that a fix that goes through the formatter gets no special handling for the shape. The owner is the construct and the embedded statement one of its parts (SHARED-FIX-013), so the line break, the column, and the shift of the later lines are the ones the formatter's phases already decide (FMT-BREAK-073, FMT-BREAK-074, FMT-PIPE-035, FMT-PIPE-041).

### The `else` stands under the closing brace that starts its line, and otherwise under its `if`

The maintainer decided that the `else` goes under the closing brace in front of it when that brace starts its line, also when the brace does not stand under the `if`: it stays in line with the braces of both branches. Behind a block on one line, the maintainer decided that it goes under its `if`, also when the `if` does not start its line. Under the start of the line, the `else` of the issue's input would look as if it belonged to the `while`. In an `else if` chain, each such `else` takes the column of the chain: that of an `else` or a closing brace of the chain that starts the line, and otherwise that of the first `if`, or of the label in front of it. A keyword or a brace in the middle of a line gives no column, so the order in which the fixes run does not matter.

### Both new fixes wait for the rule that reports the code around

A line break inside a block or a body that another rule reports for standing on one line ends that report and takes its fix away, and the code would keep a layout no rule corrects. So both fixes are withheld there (RH5120-008, RH5121-007). The class is rare, because another rule reports every member, and the fix is offered once that rule's fix has run.

### The texts of the new rules

The maintainer decided the titles, the messages, and the code-fix titles of RH5120 and RH5121 as item 11 of *Visible output changes* lists them. The question stated that RH5403 keeps its texts.

## Alternatives considered

- **RH5120 also reports the bodies of `if` and `else`** — rejected: RH5405 reports them already.
- **The RH5120 fix writes what formatting the document writes, braces included** — rejected: it changes more than the diagnostic names.
- **No RH5120 fix for a body that cannot keep its lines** — rejected: the order RH5403, RH5204, RH5120 would leave the issue's input with a diagnostic without a fix.
- **The body of a `do` moves as one piece whenever its lines do not land left of the `do`** — rejected: `do ` is narrower than one level, so braces under the `do` would stand one column right of it, where nothing stands.
- **A body whose later lines fit both readings keeps its code** — rejected: it needs a special case only for the spacing.
- **Braces around such a body, as formatting the document writes them** — rejected: the fix adds no braces.
- **Braces only inside such a body** — rejected: the fix is about the line, and the result would depend on whether an outer or a nested statement is fixed first.
- **The RH5121 fix puts the `else` where the line starts** — rejected: behind a loop header, the `else` would look like a part of the loop.
- **The RH5121 fix puts the `else` under its `if` also behind a closing brace that starts its line in another column** — rejected: the `else` would leave the line of the braces around it.
- **The RH5121 fix moves the later lines of a wrapped condition with the `else`** — rejected: it moves only the `else`, and RH5302 has a fix for the rest.
- **RH5120 also reports a body that is only `;`** — rejected: RH3102 reports it.
- **RH5403 reports an empty block only on the line of its header** — rejected: it reports a block with statements on every line.
- **A new rule for the empty block** — rejected: the block is the construct RH5403 names.
- **Rules for `catch`, `finally`, and the `while` of a `do` in this change** — rejected: the issue asks for the `else`.
- **No rule for the `else`** — rejected: only the RH5403 fix would move an `else`, and only behind a block on one line.
