# An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-073 (added), FMT-BREAK-074 (added), the non-goal of `formatter/line-breaks-statements.md` on unbraced embedded statements (narrowed to the bodies of `if` and `else`, and a non-goal added for the line break behind a label), FMT-INDENT-004 (example added; no change of its normative sentence), FMT-SWITCH-003 (clarified: the line break of FMT-BREAK-073 counts), FMT-PIPE-041 (added), FMT-PIPE-017 (changed: points to the FMT-PIPE-041 exception), FMT-PIPE-018 (changed: names both exceptions), FMT-PIPE-024 (changed: the else-if-line fact becomes the depth-anchor fact, which also covers a statement behind a label), FMT-PIPE-036 (changed: a statement behind a label is FMT-PIPE-041's), RH3208-003 (changed: the block is laid out from the first label on the line, by FMT-PIPE-041; the fix is withheld for a local function behind a label with a comment directly in front of the anchor it names), RH5403-003 (changed: a statement behind a label; the fix is withheld for the same class) |

## What

Whole-document formatting breaks the line in front of an embedded statement that is not a block, when it stands on the line on which the header of its `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement ends. The embedded statement then starts its own line, one level deeper than its owner (FMT-INDENT-004, unchanged). This includes an empty statement and every statement kind: another loop, an `if`, a nested `using`, `lock`, or `fixed`, which is indented like every other embedded statement and not stacked under its owner. The `while` of a `do` statement whose body is not a block starts its own line too, in the column of its `do`. A comment between the header and the embedded statement stays behind the header. A statement behind the closing line of a multi-line comment that starts on the header's line stays behind the comment, as a statement behind such a comment does in a block (FMT-BREAK-006). A switch section that holds such a statement is multi-line once the statement is split, so its switch is braced (FMT-SWITCH-001), as for any other statement that spans lines.

A statement behind a label stays on the label's line, as today. Its braces, its `else`, and the `while` of a `do` stand under the label, its body one level deeper than the label, and an unbraced embedded statement moves one level deeper than the label. Whole-document formatting already gives the braced forms this layout. The RH5403 code fix, which formats such a statement in place, now gives it the same layout: it no longer puts the braces under the statement's keyword. Where a line holds several labels, or something else stands in front of the label — a `case` label, another statement —, the braces stand under the first label on the line. The RH3208 fix already lays out the block of a local function behind a label from that label; its requirement now refers to the same rule. Its output does not change, except for a local function behind a label with a comment that ends directly in front of the first label on the local function's line, such as `/* a */ L: int F() => 1;`, or, when no label's colon stands on that line, that begins on a label's colon line and ends directly in front of the local function, such as `L: /* a` ⏎ `b */ int F() => 1;`: the fix is no longer offered there, and the diagnostic stays (RH3208-003). The RH5403 fix is not offered for a statement in the same position either (RH5403-003).

The bodies of `if` and `else` are not affected: the formatter braces them (FMT-STRUCT-001), and a body it leaves unbraced keeps the line breaks the author wrote. An `else if` stays on its `else`'s line. The RH5403 fix keeps an `if` that does not start its line for another reason — behind another statement, or on a loop header's line — where it is, with its braces under the `if` keyword, as today. RH5204 does not change: it checks the column formatting the document writes.

## Why

The formatter kept an unbraced embedded statement on its owner's line, even `while (x)x = false;` without a space, so input without trivia, such as generated code, kept these shapes (thoenissen/Reihitsu#2250). Without braces, only the line and the indentation show what a loop or a resource statement controls. An embedded `if` on the line of a `while` header was the one case that had a target layout of its own (thoenissen/Reihitsu#2232, point 2); it is a case of the same rule.

For a statement behind a label, whole-document formatting and the RH5403 fix disagreed: the formatter put the braces at the label's column, and the fix put them under the statement's keyword, three or more columns further right. RH5204 reported the fix's result, and formatting the document moved the braces again (thoenissen/Reihitsu#2232, point 1). The maintainer decided against both of the proposals in the issue. The first was braces under the `if`. The second was a label on a line of its own. The maintainer kept the layout whole-document formatting already gives, because it keeps the label connected to its statement. The fix now follows the formatter, and the RH3208 fix, which already did, is laid out by the same rule.

## Visible output changes

1. Formatter — the unbraced embedded statement of a loop, `using`, `lock`, or `fixed` starts its own line, one level deeper than its owner; a nested `using` or `fixed` is indented, not stacked:

   ```csharp
   // input
   using System.IO;

   class C
   {
       unsafe void M(bool x, string s, int[] xs)
       {
           while (x)x = false;
           foreach (var c in s) x = false;
           lock (this) x = false;
           using (var m = new MemoryStream()) using (var n = new MemoryStream()) { }
           fixed (int* p = xs) fixed (int* q = xs) { }
           for (;;) x = false;
       }
   }
   ```

   ```csharp
   // before
   using System.IO;

   class C
   {
       unsafe void M(bool x, string s, int[] xs)
       {
           while (x)x = false;

           foreach (var c in s) x = false;

           lock (this) x = false;

           using (var m = new MemoryStream()) using (var n = new MemoryStream())
               {
               }

           fixed (int* p = xs) fixed (int* q = xs)
               {
               }

           for (;;) x = false;
       }
   }
   ```

   ```csharp
   // after
   using System.IO;

   class C
   {
       unsafe void M(bool x, string s, int[] xs)
       {
           while (x)
               x = false;

           foreach (var c in s)
               x = false;

           lock (this)
               x = false;

           using (var m = new MemoryStream())
               using (var n = new MemoryStream())
               {
               }

           fixed (int* p = xs)
               fixed (int* q = xs)
               {
               }

           for (;;)
               x = false;
       }
   }
   ```

2. Formatter — an embedded statement that is itself a loop or an `if`, an empty statement, and a comment behind the header:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b, bool x, bool y, string s)
       {
           while (b) if (x) { } else if (y) { M(a, b, x, y, s); }
           while (a) while (b) x = false;
           while (a) ;
           foreach (var c in s) /* c */ x = false;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, bool b, bool x, bool y, string s)
       {
           while (b) if (x)
               {
               }
               else if (y)
               {
                   M(a, b, x, y, s);
               }

           while (a) while (b) x = false;

           while (a);

           foreach (var c in s) /* c */ x = false;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, bool b, bool x, bool y, string s)
       {
           while (b)
               if (x)
               {
               }
               else if (y)
               {
                   M(a, b, x, y, s);
               }

           while (a)
               while (b)
                   x = false;

           while (a)
               ;

           foreach (var c in s) /* c */
               x = false;
       }
   }
   ```

3. Formatter — a `do` statement whose body is not a block, also behind a comment:

   ```csharp
   // input
   class C
   {
       void M(bool x)
       {
           do x = false; while (x);
           do x = false; /* d */ while (x);
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x)
       {
           do x = false; while (x);

           do x = false; /* d */ while (x);
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x)
       {
           do
               x = false;
           while (x);

           do
               x = false; /* d */
           while (x);
       }
   }
   ```

4. Formatter — a statement behind a label keeps the label's line; its unbraced body moves one level deeper than the label, and the `while` of a `do` stands under the label:

   ```csharp
   // input
   class C
   {
       void M(bool a)
       {
       W: while (a) a = false;
       D: do a = false; while (a);
       end: ;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a)
       {
           W: while (a) a = false;
           D: do a = false; while (a);
           end: ;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a)
       {
           W: while (a)
               a = false;
           D: do
               a = false;
           while (a);
           end: ;
       }
   }
   ```

5. RH5403 code fix — a statement behind a label; its braces, its `else`, and the `while` of a `do` move under the first label on the line, also behind a `case` label or another statement:

   ```csharp
   // input
   class C
   {
       void M(bool a, int c)
       {
           L: if (a) { c++; } else { c--; }
           D: do { a = false; } while (a);
           A: B: if (a) { c++; }

           switch (c)
           {
               case 1: K: if (a) { c++; }
                   break;
           }

           c++; J: if (a) { c++; }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, int c)
       {
           L: if (a)
              {
                  c++;
              }
              else
              {
                  c--;
              }
           D: do
              {
                  a = false;
              }
              while (a);
           A: B: if (a)
                 {
                     c++;
                 }

           switch (c)
           {
               case 1: K: if (a)
                          {
                              c++;
                          }
                   break;
           }

           c++; J: if (a)
                   {
                       c++;
                   }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, int c)
       {
           L: if (a)
           {
               c++;
           }
           else
           {
               c--;
           }
           D: do
           {
               a = false;
           }
           while (a);
           A: B: if (a)
           {
               c++;
           }

           switch (c)
           {
               case 1: K: if (a)
                       {
                           c++;
                       }
                   break;
           }

           c++; J: if (a)
                {
                    c++;
                }
       }
   }
   ```

   RH5204 reports the braces under `K` and under `J` in the result, as it reports the braces the fix writes today for every statement that does not start its line: formatting the document gives `K:` and `J:` lines of their own, and the braces move with them. The braces under `L`, `D`, and `A` are not reported.

   An `if` behind another statement or on the line of a loop header keeps its braces under the `if` keyword, as today: for `a++; if (a > 0) { a--; }` and `while (b) if (a) { a = false; }`, the fix still leaves the `if` on its line and puts the braces under it, and RH5204 reports them, as today.

6. Other code fixes that format a lambda or an anonymous-method block lay out an unbraced embedded statement in it like whole-document formatting does. This was checked for RH3004, RH5205, and RH5111. Fixes that keep each statement of the block they lay out as a part with its own code, such as RH5403, RH5404, and RH5417, do not change such a statement. Neither do the brace fixes of RH5405, RH5406, and RH5407, which move the body as written. Example, RH5205 (`Action f = () =>` with the block four columns right of its column):

   ```csharp
   // input
   using System;

   class C
   {
       void M(bool a)
       {
           Action f = () =>
               {
                   while (a) a = false;
               };
       }
   }
   ```

   ```csharp
   // before
   using System;

   class C
   {
       void M(bool a)
       {
           Action f = () =>
                      {
                          while (a) a = false;
                      };
       }
   }
   ```

   ```csharp
   // after
   using System;

   class C
   {
       void M(bool a)
       {
           Action f = () =>
                      {
                          while (a)
                              a = false;
                      };
       }
   }
   ```

7. Formatter — a loop split in a switch section makes the section multi-line, so the switch is braced:

   ```csharp
   // input
   class C
   {
       void M(bool a, int c)
       {
           switch (c)
           {
               case 1: while (a) a = false; break;
               case 2: a = true; break;
           }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, int c)
       {
           switch (c)
           {
               case 1:
                   while (a) a = false;
                   break;

               case 2:
                   a = true;
                   break;
           }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, int c)
       {
           switch (c)
           {
               case 1:
                   {
                       while (a)
                           a = false;
                   }
                   break;

               case 2:
                   {
                       a = true;
                   }
                   break;
           }
       }
   }
   ```

   The same holds for a one-line `do … while` and for `for`, `foreach`, `lock`, `using`, and `fixed` with an unbraced body in a section.

## Decisions

### An unbraced embedded statement starts its own line, one level deeper than its owner

The maintainer answered A to the first question of thoenissen/Reihitsu#2250 and confirmed the rule on examples. An unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` that shares its owner's line starts its own line, one level deeper than its owner. The `while` of a `do` with an unbraced body starts its own line too. A nested `using`, `lock`, or `fixed` is indented like every other embedded statement and is not stacked. A comment behind the header stays there. An `if` or `else` body that the formatter leaves unbraced is not affected. An `else if` stays on its `else`'s line. This covers the embedded `if` of a `while` header (thoenissen/Reihitsu#2232, point 2).

### An empty embedded statement moves too

The maintainer answered A: `while (a) ;` becomes `while (a)` with `;` on the next line, one level deeper, like any other embedded statement.

### A switch section that holds a split statement is braced

The maintainer answered A: the split statement spans two lines, so its section is multi-line like any other (FMT-SWITCH-003), and every section of its switch is braced (FMT-SWITCH-001). The switch rule gets no exception for these line breaks.

### A statement behind a label keeps its label's line and is laid out from the label

The maintainer answered C. The label stays on the statement's line. Braces, an `else`, and the `while` of a `do` stand under the label. The body is one level deeper than the label, and so is an unbraced embedded statement. `end: ;` stays as it is. The RH5403 fix writes the same layout. This replaces the earlier proposal of thoenissen/Reihitsu#2232, braces under the `if` keyword, which the maintainer withdrew. A label on a line of its own was rejected, because it loses the label's connection to its statement.

### The braces stand under the first label on the line

The maintainer confirmed that a label is the first element of its line, that two labels side by side are fine, and that the RH5403 fix puts the braces under the first label of the line: `A: B: if` under `A`, and `case 1: L: if` under `L`, which whole-document formatting then moves onto a line of its own. The column is the label's, not the start of the line, so what stands in front of the label does not move the braces. A comment in front of the label is the exception: the fixes are withheld there (next decision). The RH3208 fix already lays out a labeled local function this way; RH3208-003 now refers to FMT-PIPE-041 instead of stating the rule a second time, so one rule decides where the lines of a statement behind a label stand for both fixes.

### The RH3208 and RH5403 fixes are withheld behind a label with a comment in front of the anchor

Both fixes lay out a statement behind a label from an anchor: the first label on the line of the statement's first token (FMT-PIPE-041), or that token when no label's colon stands on its line. Whole-document formatting gives a label behind a token, such as a `case` label or another statement, a line of its own, but it keeps a label or a statement behind a comment on its line and lays the statement out from its depth. Where a comment stands in front of the anchor on its line, the fixes therefore laid the block out from a column several columns right of the one whole-document formatting gives it, and formatting the result moved the block again (SHARED-FIX-007): the RH5403 fix for `/* a */ L: if (a) { c++; }`, for `/* a` ⏎ `b */ L: if (a) { c++; }`, and for `L: /* a` ⏎ `b */ if (a) { c++; }`, and the RH3208 fix for `L: /* a` ⏎ `b */ int F() => 1;`. Such a comment is a shape people seldom write, so both fixes are withheld for one class, stated by its cause, and the diagnostic stays (RH3208-003, RH5403-003, `sdd/policy.md`, *Code-fix coverage*): the statement stands behind a label, and a comment stands in the gap directly in front of the anchor, with no token between them, and ends on the anchor's line, where either the anchor is a label or the comment begins on the line of a label's colon. The class includes positions where the RH3208 fix writes the column whole-document formatting writes, such as `/* a */ L: int F() => 1;`, so that one class serves both fixes. On the other side of it the fixes stay offered: a comment behind the anchor, as in `A: /* x */ B: if (a) { c++; }` or `K: /* k */ if (a) { c++; }`, a comment that ends on a line of its own, a comment that begins below a label on a line of its own, as in `L:` ⏎ `/* a */ if (a) { c++; }`, and a comment with a token between it and the anchor, as in `/* x */ c++; L: if (a) { c++; }`, where the braces stand under `L`. The `if` of an `else if` is laid out by FMT-PIPE-036 and is not part of the class.

### RH5204 checks the column formatting the document writes

The maintainer decided that RH5204 checks the column the formatter would write, which is what it does today, so RH5204 does not change. This withdraws the earlier answer that RH5204 accepts the column under the first token of a statement that does not start its line as well. The braces under the label of `L: if` are not reported. Braces under the keyword are reported for `K: if`, `else if`, `else while`, and for the RH5403 fix's own result on `c++; if` and `while (a) if`, as is every brace outside the depth column of a statement whose lines mix columns.

### The RH5403 fix leaves an embedded `if` on its loop's line

The maintainer answered C: for `while (a) if (c > 0) { c--; }`, the RH5403 fix keeps today's result, with the `if` on the `while` line and its braces under the `if`. A diagnostic that reports an embedded statement on its owner's line, with a fix that moves it, is a change of its own.

### Braces for loop and resource bodies are a separate change

The maintainer answered C. Whether the formatter adds braces to the bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, as it does for `if` and `else`, is decided in a change of its own. That change also decides what happens to a `using`, `lock`, or `fixed` nested directly in one of the same kind, and the scope of RH5405. The layout decided here has to hold regardless, because some bodies cannot be braced.

### No analyzer rule reports the new line breaks

No rule reports an embedded statement on its owner's line. RH5103 excludes embedded statements by its non-goals. The formatter may do more than the analyzers ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)), so this change adds no diagnostic.

## Alternatives considered

- **Keep the embedded statement on its owner's line and put one space behind `)`** — rejected: the maintainer chose the line break (thoenissen/Reihitsu#2250, question c, moot after answer A).
- **Stack a nested `using`, `lock`, or `fixed` under its owner** — rejected: it contradicts FMT-INDENT-004 and the repository's own sources, and the maintainer chose the indented layout.
- **Keep a switch unbraced when only such a line break makes a section multi-line** — rejected: it needs an exception in the switch rule, and the maintainer chose the braced switch.
- **Braces of a statement behind a label under the statement's keyword** — rejected: the maintainer withdrew it in favour of the label's column, which whole-document formatting already writes.
- **A label on a line of its own, with the statement below it in the label's column** — rejected: it separates the label from its statement.
- **Lay out a statement behind a label from the start of its line** — rejected: behind a `case` label, an enclosing block's `{`, or another statement, the line starts elsewhere than the label, and the maintainer chose the first label on the line.
- **RH5204 accepts the column under the first token of a statement that does not start its line** — withdrawn by the maintainer: RH5204 checks the column formatting the document writes.
- **The RH3208 and RH5403 fixes behind a comment in front of the anchor write the column whole-document formatting gives the statement** — rejected: it needs a second statement of the label rule beside FMT-PIPE-041 for a rare comment, and a rare class in a code fix is refused, not modelled.
- **Withhold only the cells found broken, each fix for its own** — rejected: a refusal is stated by its cause, and one class for both fixes keeps them in agreement where they lay out from the same anchor.
- **The RH5403 fix moves an embedded `if` off its loop's line, or a new diagnostic in this change** — rejected: the maintainer kept the fix's result and made the diagnostic a change of its own.
