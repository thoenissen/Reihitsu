# An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-070 (added), FMT-BREAK-071 (added), the non-goal of `formatter/line-breaks-statements.md` on unbraced embedded statements (narrowed to the bodies of `if` and `else`, and a non-goal added for the line break behind a label), FMT-INDENT-004 (examples added; no change of its normative sentence), FMT-PIPE-041 (added), FMT-PIPE-017 (changed: points to the FMT-PIPE-041 exception), FMT-PIPE-024 (changed: the line-start-layout fact also covers a statement behind a label), FMT-PIPE-036 (changed: a statement behind a label is FMT-PIPE-041's), RH5204-007 (added), RH5403-003 (changed: a statement behind a label) |

## What

Whole-document formatting breaks the line in front of an embedded statement that is not a block, when it stands on the line on which the header of its `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement ends. The embedded statement then starts its own line, one level deeper than its owner (FMT-INDENT-004, unchanged). This includes an empty statement and every statement kind: another loop, an `if`, a nested `using`, `lock`, or `fixed`, which is indented like every other embedded statement and not stacked under its owner. The `while` of a `do` statement whose body is not a block starts its own line too, in the column of its `do`. A comment between the header and the embedded statement stays behind the header. A statement behind the closing line of a multi-line comment that starts on the header's line stays behind the comment, as a statement behind such a comment does in a block (FMT-BREAK-006).

A statement behind a label stays on the label's line, as today. Its braces, its `else`, and the `while` of a `do` stand under the label, its body one level deeper than the label, and an unbraced embedded statement moves one level deeper than the label. Whole-document formatting already gives the braced forms this layout. The RH5403 code fix, which formats such a statement in place, now gives it the same layout: it no longer puts the braces under the statement's keyword.

RH5204 accepts two columns for the lines of a statement that does not start its line: the depth column and the column under the statement's first token, with the body one level deeper. It reports a line only when it stands in neither column.

The bodies of `if` and `else` are not affected: the formatter braces them (FMT-STRUCT-001), and a body it leaves unbraced keeps the line breaks the author wrote. An `else if` stays on its `else`'s line.

## Why

The formatter kept an unbraced embedded statement on its owner's line, even `while (x)x = false;` without a space, so input without trivia, such as generated code, kept these shapes (thoenissen/Reihitsu#2250). Without braces, only the line and the indentation show what a loop or a resource statement controls. An embedded `if` on the line of a `while` header was the one case that had a target layout of its own (thoenissen/Reihitsu#2232, point 2); it is a case of the same rule.

For a statement behind a label, whole-document formatting and the RH5403 fix disagreed: the formatter put the braces at the label's column, and the fix put them under the statement's keyword, three or more columns further right. RH5204 reported the fix's result, and formatting the document moved the braces again (thoenissen/Reihitsu#2232, point 1). The maintainer decided against both of the proposals in the issue. The first was braces under the `if`. The second was a label on a line of its own. The maintainer kept the layout whole-document formatting already gives, because it keeps the label connected to its statement. The fix now follows the formatter.

RH5204 reported the columns that a code fix writes when it formats a statement in place without moving its first token, such as `a++; if (a > 0) { … }` from the RH5403 fix. Both columns are written by a Reihitsu tool. The depth column is written by whole-document formatting, which puts such a statement on a line of its own or, behind a label, keeps the label's column. The column under the statement's first token is written by a code fix (FMT-PIPE-017). A rule that reports either column reports a tool's own result (SHARED-DIAG-010).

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

5. RH5403 code fix — a statement behind a label; its braces, its `else`, and the `while` of a `do` move under the label:

   ```csharp
   // input
   class C
   {
       void M(bool a, int c)
       {
           L: if (a) { c++; } else { c--; }
           D: do { a = false; } while (a);
           A: B: if (a) { c++; }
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
       }
   }
   ```

   An `if` behind another statement or on the line of a loop header keeps its braces under the `if` keyword, as today: for `a++; if (a > 0) { a--; }` and `while (b) if (a) { a = false; }`, the fix still leaves the `if` on its line and puts the braces under it.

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

7. RH5204 — the lines of a statement that does not start its line are not reported under the statement's first token:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool y, int c)
       {
           L: if (a)
           {
               c++;
           }

           K: if (a)
              {
                  c++;
              }

           c++; if (c > 0)
                {
                    c--;
                }

           if (a)
           {
           }
           else while (y)
                {
                    y = false;
                }
       }
   }
   ```

   Before: RH5204 reports the braces of `K: if (a)`, of `c++; if (c > 0)`, and of `else while (y)`, six diagnostics in all. After: nothing is reported.

## Decisions

### An unbraced embedded statement starts its own line, one level deeper than its owner

The maintainer answered A to the first question of thoenissen/Reihitsu#2250 and confirmed the rule on examples. An unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` that shares its owner's line starts its own line, one level deeper than its owner. The `while` of a `do` with an unbraced body starts its own line too. A nested `using`, `lock`, or `fixed` is indented like every other embedded statement and is not stacked. A comment behind the header stays there. An `if` or `else` body that the formatter leaves unbraced is not affected. An `else if` stays on its `else`'s line. This covers the embedded `if` of a `while` header (thoenissen/Reihitsu#2232, point 2).

### An empty embedded statement moves too

The maintainer answered A: `while (a) ;` becomes `while (a)` with `;` on the next line, one level deeper, like any other embedded statement.

### A statement behind a label keeps its label's line and is laid out from the label

The maintainer answered C. The label stays on the statement's line. Braces, an `else`, and the `while` of a `do` stand under the label. The body is one level deeper than the label, and so is an unbraced embedded statement. `end: ;` stays as it is. The RH5403 fix writes the same layout. This replaces the earlier proposal of thoenissen/Reihitsu#2232, braces under the `if` keyword, which the maintainer withdrew. A label on a line of its own was rejected, because it loses the label's connection to its statement.

### RH5204 accepts both columns

The maintainer answered A. For a statement that does not start its line, RH5204 accepts the depth column and the column under the statement's first token, with the body one level deeper.

### Braces for loop and resource bodies are a separate change

The maintainer answered C. Whether the formatter adds braces to the bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, as it does for `if` and `else`, is decided in a change of its own. That change also decides what happens to a `using`, `lock`, or `fixed` nested directly in one of the same kind, and the scope of RH5405. The layout decided here has to hold regardless, because some bodies cannot be braced.

### No analyzer rule reports the new line breaks

No rule reports an embedded statement on its owner's line. RH5103 excludes embedded statements by its non-goals. The formatter may do more than the analyzers ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)), so this change adds no diagnostic.

## Alternatives considered

- **Keep the embedded statement on its owner's line and put one space behind `)`** — rejected: the maintainer chose the line break (thoenissen/Reihitsu#2250, question c, moot after answer A).
- **Stack a nested `using`, `lock`, or `fixed` under its owner** — rejected: it contradicts FMT-INDENT-004 and the repository's own sources, and the maintainer chose the indented layout.
- **Braces of a statement behind a label under the statement's keyword** — rejected: the maintainer withdrew it in favour of the label's column, which whole-document formatting already writes.
- **A label on a line of its own, with the statement below it in the label's column** — rejected: it separates the label from its statement.
- **RH5204 expects only the column under the statement's first token, or accepts it only behind a label** — rejected: each would report a column that whole-document formatting or a code fix writes.
