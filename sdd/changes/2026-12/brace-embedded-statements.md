# The formatter braces the bodies of loops, `using`, `lock`, and `fixed`

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-001 (changed: every unbraced body, not only that of `if` and `else`), FMT-STRUCT-002 (changed: the comments of every braced body), FMT-STRUCT-003 (changed: which bodies stay unbraced, for every body), FMT-STRUCT-026 (clarified: no line break in front of the `while` of a `do`), FMT-BREAK-036 (changed: names `fixed` and `do`, and braces the formatter inserts), FMT-BREAK-044 (changed: the bodies it keeps unbraced), FMT-BREAK-073 and FMT-BREAK-074 (changed: narrowed to the bodies left without braces), FMT-INDENT-004 (examples only), FMT-SWITCH-003 (changed: the braces of a loop body are the lines it counts), FMT-PIPE-013 (clarified: every wrapped body), FMT-PIPE-026 (example only), RH5403-003 (clarified: how formatting lays out an `if` on a loop's line), SHARED-BRACE-001 (clarified: why no rule reports these bodies), the non-goal of `formatter/structural-transforms.md` on these bodies (removed) |
| Depends on | [An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label](embedded-statement-lines.md) |

## What

The formatter wraps the unbraced body of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement in a block, as it already does for `if` and `else`. This holds whatever statement the body is: an `if`, another loop, an empty statement, whose `;` stays inside the block, and a `using`, `lock`, or `fixed` directly in one of the same kind.

Comments never keep such a body unbraced: a comment behind the header stays behind it, one above the body or behind it goes into the block with the body, and one on its own line above the `while` of a `do` stays above the `while`. A body stays unbraced in the two cases in which the body of an `if` does: a directive stands between the header and the body, or an `#if` group starts inside the body and ends behind it. Such a body keeps the layout it has today: a line of its own, one level deeper than its owner, and the `while` of a `do` on a line of its own.

No analyzer rule changes. RH5405 and RH5406 still report only the bodies of `if` and `else`.

## Why

An unbraced body invites the same error behind a loop header as behind an `if`: a second statement is added that only looks as if the header controlled it. The formatter braced the one and only indented the other, so two bodies with the same risk had two shapes (thoenissen/Reihitsu#2412). [The change that gave these bodies a line of their own](embedded-statement-lines.md) left the braces to this change and asked that its layout keep working for bodies that cannot be braced.

## Visible output changes

1. Formatter — the body of each of the seven statements gets braces, a `using` or `fixed` nested in one of the same kind included:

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

   ```csharp
   // after
   using System.IO;

   class C
   {
       unsafe void M(bool x, string s, int[] xs)
       {
           while (x)
           {
               x = false;
           }

           foreach (var c in s)
           {
               x = false;
           }

           lock (this)
           {
               x = false;
           }

           using (var m = new MemoryStream())
           {
               using (var n = new MemoryStream())
               {
               }
           }

           fixed (int* p = xs)
           {
               fixed (int* q = xs)
               {
               }
           }

           for (;;)
           {
               x = false;
           }
       }
   }
   ```

2. Formatter — a body that is an `if`, another loop, or an empty statement, and the body of a `do`:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b, bool x, bool y, string s)
       {
           while (b) if (x) { } else if (y) { M(a, b, x, y, s); }
           while (a) while (b) x = false;
           while (a) ;
           do x = false; while (x);
           do ; while (x);
       }
   }
   ```

   ```csharp
   // before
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

           do
               x = false;
           while (x);

           do
               ;
           while (x);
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
           {
               if (x)
               {
               }
               else if (y)
               {
                   M(a, b, x, y, s);
               }
           }

           while (a)
           {
               while (b)
               {
                   x = false;
               }
           }

           while (a)
           {
               ;
           }

           do
           {
               x = false;
           }
           while (x);

           do
           {
               ;
           }
           while (x);
       }
   }
   ```

3. Formatter — comments. A comment behind the header stays there, the comments of the body go into the block, and a comment above the `while` of a `do` stays above it. Blank lines between the header and the first comment above the body are removed, as behind the opening brace of every block:

   ```csharp
   // input
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs) // head
               // leading
               M(xs, a); // trailing
           while (a)

               // above
               a = false;
           do /* d */ M(xs, a); /* block */ while (a);
           do
               M(xs, a);
           // footer
           while (a);
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs) // head

               // leading
               M(xs, a); // trailing

           while (a)

               // above
               a = false;

           do /* d */
               M(xs, a); /* block */
           while (a);

           do
               M(xs, a);

           // footer
           while (a);
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs) // head
           {
               // leading
               M(xs, a); // trailing
           }

           while (a)
           {
               // above
               a = false;
           }

           do /* d */
           {
               M(xs, a); /* block */
           }
           while (a);

           do
           {
               M(xs, a);
           }

           // footer
           while (a);
       }
   }
   ```

4. Formatter — directives. The first two bodies stay unbraced and keep their layout; the third, with a directive behind it, and the fourth, with a conditional group wholly inside it, get braces:

   ```csharp
   // input
   class C
   {
       void M(bool a, int b)
       {
           while (a)
   #pragma warning disable CS0618
               a = b > 2;
   #pragma warning restore CS0618

           while (a)
               M(a,
   #if !X
                 b);
   #else
                 0);
   #endif

           do
               a = b > 5;
   #pragma warning disable CS0618
           while (a);
   #pragma warning restore CS0618

           while (a)
               M(a,
   #if !X
                 b
   #else
                 0
   #endif
                 );
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, int b)
       {
           while (a)
   #pragma warning disable CS0618
               a = b > 2;
   #pragma warning restore CS0618

           while (a)
               M(a,
   #if !X
                 b);
   #else
                 0);
   #endif

           do
               a = b > 5;
   #pragma warning disable CS0618
           while (a);
   #pragma warning restore CS0618

           while (a)
               M(a,
   #if !X
                 b
   #else
                 0
   #endif
                 );
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, int b)
       {
           while (a)
   #pragma warning disable CS0618
               a = b > 2;
   #pragma warning restore CS0618

           while (a)
               M(a,
   #if !X
                 b);
   #else
                 0);
   #endif

           do
           {
               a = b > 5;
           }
   #pragma warning disable CS0618
           while (a);
   #pragma warning restore CS0618

           while (a)
           {
               M(a,
   #if !X
                 b
   #else
                 0
   #endif
                 );
           }
       }
   }
   ```

5. Formatter — a loop is followed by a blank line when another statement of its block stands behind the new closing brace, as behind every closing brace. Behind a label, the braces stand under the label:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           while (b) b = false;
           a = b;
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
       void M(bool a, bool b)
       {
           while (b)
               b = false;
           a = b;
           W: while (a)
               a = false;
           D: do
               a = false;
           while (a);
           end: ;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, bool b)
       {
           while (b)
           {
               b = false;
           }

           a = b;
           W: while (a)
           {
               a = false;
           }

           D: do
           {
               a = false;
           }
           while (a);
           end: ;
       }
   }
   ```

6. Formatter — a loop in a switch section. The section was multi-line and its switch braced already; only the braces of the loop are new:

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
                       {
                           a = false;
                       }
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

7. Formatter — inside an interpolation of a non-verbatim interpolated string before C# 11, which cannot hold a line break, the body gets its braces on the line, spaced as those of an `if` there today. When the interpolation holds a documentation comment, the body stays unbraced, as that of an `if` does:

   ```csharp
   // input
   class C
   {
       string M(bool b)
       {
           var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
           var t = $"a {F(() => { while (b) return 1; return 2; })} b";

           return y + t;
       }

       int F(System.Func<int> f)
       {
           return f();
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       string M(bool b)
       {
           var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
           var t = $"a {F(() => { while (b) return 1; return 2; })} b";

           return y + t;
       }

       int F(System.Func<int> f)
       {
           return f();
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       string M(bool b)
       {
           var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
           var t = $"a {F(() => { while (b) {return 1; }return 2; })} b";

           return y + t;
       }

       int F(System.Func<int> f)
       {
           return f();
       }
   }
   ```

8. Code fixes — a fix that lays out code holding such a body through the formatter braces the body, as it braces that of an `if` today. The affected fixes are RH2001, RH3004, RH3202, RH3203, RH3205, RH3206, RH3207, RH3208, RH3209, RH3210, RH5111, RH5112, RH5115, RH5116, RH5201, RH5205, RH5206, RH5207, RH5301, RH5302, RH5408, and RH7101, where the code they lay out holds a lambda or an anonymous method with a block. RH3004 leaves the statements of the block it converts as written and braces only a body nested deeper, in a lambda in the expression it converts. Fixes that keep each part of the construct with its own code do not brace such a body: RH5102, RH5110, RH5403, RH5404, and RH5417 were checked. Neither do RH5113, which only moves the semicolon, and the brace fixes of RH5405, RH5406, and RH5407, which move the body as written. Example, RH5205:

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
                          while (a)
                              a = false;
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
                          {
                              a = false;
                          }
                      };
       }
   }
   ```

## Decisions

### Every unbraced body gets braces, whatever statement it is

The maintainer chose one rule without exceptions, as for `if` and `else`. A `using`, `lock`, or `fixed` directly in one of the same kind is braced like any other body; the nested statement stands in the column the indented layout gave it.

### An empty statement gets braces and keeps its `;`

The maintainer chose what `if (a) ;` already gives. Replacing the `;` by the braces would remove code the author wrote.

### A body stays unbraced exactly where the body of an `if` does

The maintainer chose the same two cases as for `if` and `else`: a directive between the header and the body, and an `#if` group that starts inside the body and ends behind it. Comments never keep a body unbraced. An interpolation that cannot hold a line break and holds a documentation comment keeps the bodies of `if` and `else` unbraced under FMT-BREAK-044, because a separator next to the comment would be a line break and the code would no longer compile; the same reason keeps every other body unbraced there.

### The layout of a body without braces stays

FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 stay for the bodies that get no braces. They are narrowed to those bodies, not retired: a body with a conditional group that ends behind it can still stand on its header's line, and the `while` of a `do` on the body's.

### No rule reports the bodies the formatter braces

The maintainer decided that RH5405 and RH5406 do not change. They are rules about `if` and `else`, and widening them would bring new warnings to every project that uses the analyzers, while the formatter corrects the bodies without them ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

### One requirement states the braces of every body

FMT-STRUCT-001 to FMT-STRUCT-003 are widened instead of being repeated for the seven statements, since every condition is the same.

## Alternatives considered

- **Leave a `using`, `lock`, or `fixed` directly in one of the same kind unbraced** — rejected: the maintainer chose one rule without exceptions.
- **Leave an empty statement unbraced, or replace its `;` by the braces** — rejected: the maintainer chose the result `if (a) ;` has, and the second option removes code.
- **Leave a body with a comment between the header and the body unbraced** — rejected: the comment keeps its place, so nothing is gained.
- **Declare a directive between a header and its unbraced body unsupported** — declined by the maintainer: a file with such a directive is still formatted, and the fixes on it are still offered.
- **Report the bodies with RH5405 and RH5406, or with rules of their own** — rejected: the maintainer decided that only the formatter braces them.
- **Retire FMT-BREAK-073 and FMT-BREAK-074** — rejected: bodies that get no braces still need the layout.
