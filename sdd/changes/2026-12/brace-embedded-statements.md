# The formatter braces the bodies of loops, `using`, `lock`, and `fixed`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-001 (changed: every unbraced body, not only that of `if` and `else`), FMT-STRUCT-002 (changed: the comments of every braced body), FMT-STRUCT-003 (changed: which bodies stay unbraced, for every body), FMT-STRUCT-026 (clarified: no line break in front of the `while` of a `do`), FMT-BREAK-036 (changed: names `fixed` and `do`, and braces the formatter inserts), FMT-BREAK-044 (changed: the bodies it keeps unbraced), FMT-BREAK-073 and FMT-BREAK-074 (changed: narrowed to the bodies left without braces), FMT-INDENT-004 (examples only), FMT-SWITCH-003 (changed: the braces of a loop body are the lines it counts), FMT-PIPE-013 (clarified: every wrapped body), FMT-PIPE-026 (example only), FMT-DOC-014 (clarified: every unbraced body FMT-BREAK-044 keeps unbraced, not only that of `if` and `else`; its example), RH5403-003 (clarified: how formatting lays out an `if` on a loop's line), SHARED-BRACE-001 (clarified: why no rule reports these bodies), the non-goal of `formatter/structural-transforms.md` on these bodies (removed) |
| Depends on | [An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label](embedded-statement-lines.md) |

## What

The formatter wraps the unbraced body of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement in a block, as it already does for `if` and `else`. This holds whatever statement the body is: an `if`, another loop, an empty statement, whose `;` stays inside the block, and a `using`, `lock`, or `fixed` directly in one of the same kind.

Comments never keep such a body unbraced: a comment behind the header stays behind it, one above the body or behind it goes into the block with the body, and one on its own line above the `while` of a `do` stays above the `while`. A body stays unbraced where the body of an `if` does: a directive stands between the header and the body, or a conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands inside the body and its group does not lie wholly inside the body. Such a group ends behind the body, or starts in front of it, for example in the header, and ends inside it. The only other body that stays unbraced stands in an interpolation that cannot hold a line break and that holds a documentation comment (item 7); it stays on its line. Every other unbraced body keeps the layout it has today: a line of its own, one level deeper than its owner, and the `while` of a `do` on a line of its own.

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

   Behind `if (a) ;`, the formatter already gives the `;` a block, and RH3102 then offers its fix, which removes an empty statement from a block (RH3102-003, unchanged). The same now holds behind the seven statements: RH3102 reports the `;` of `while (a) ;` as before, and once the document is formatted, its fix is offered there.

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

4. Formatter — directives. The first two bodies, behind a directive and with a conditional group that does not lie wholly inside them, stay unbraced and keep their layout; the third, with a directive behind it, and the fourth, with a conditional group wholly inside it, get braces:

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

   The body in which a conditional group ends that starts in the header stays unbraced as well; the body behind a group that ends in the header gets braces:

   ```csharp
   // input
   class C
   {
       void M(bool a, int b)
       {
           while (b > (1
#if !X
               + 1)) M(a,
#else
               + 2)) M(!a,
#endif
               b);

           while (b > (3
#if !X
               + 1
#else
               + 2
#endif
               )) M(a, b);
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, int b)
       {
           while (b > (1
#if !X
                       + 1))
               M(a,
#else
               + 2)) M(!a,
#endif
                 b);

           while (b > (3
#if !X
                       + 1
#else
               + 2
#endif
               ))
               M(a, b);
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, int b)
       {
           while (b > (1
#if !X
                       + 1))
               M(a,
#else
               + 2)) M(!a,
#endif
                 b);

           while (b > (3
#if !X
                       + 1
#else
               + 2
#endif
               ))
           {
               M(a, b);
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
           var u = $"a {F(() => { while (b) /* d */ return 1; return 2; })} b";

           return y + t + u;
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
           var u = $"a {F(() => { while (b) /* d */ return 1; return 2; })} b";

           return y + t + u;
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
           var u = $"a {F(() => { while (b) /* d */ {return 1; }return 2; })} b";

           return y + t + u;
       }

       int F(System.Func<int> f)
       {
           return f();
       }
   }
   ```

8. Code fixes — a fix braces such a body wherever it lays out the code that holds the body as formatting the document lays it out, as it braces the body of an `if` there today. A fix does so with everything it hands to the formatter, apart from the parts it keeps with their own code; and a part that cannot keep its lines, such as a lambda whose brace would otherwise start left of the statement, is laid out as formatting lays it out too (FMT-PIPE-035, unchanged). Where a fix keeps the code around the body as written, the body stays as written. Examples, not a complete list: RH3202, RH5205, and RH7101 format all of the code they lay out, and RH5102, RH5303, RH5305, and RH5404 brace a body in a part that cannot keep its lines; RH5113, which only moves a semicolon, and RH5405, which moves the body it braces as written, leave a loop's body inside that code alone. Example, RH5205:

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

   Example, RH5102, whose lambda cannot keep its lines:

   ```csharp
   // input
   using System.Collections.Concurrent;

   class C
   {
       int M(ConcurrentDictionary<int, int> d, int key, bool b)
       {
           return d.GetOrAdd(key, k =>
           {
               while (b) b = false;
               return k;
           });
       }
   }
   ```

   ```csharp
   // before
   using System.Collections.Concurrent;

   class C
   {
       int M(ConcurrentDictionary<int, int> d, int key, bool b)
       {
           return d.GetOrAdd(key,
                             k =>
                             {
                                 while (b)
                                     b = false;

                                 return k;
                             });
       }
   }
   ```

   ```csharp
   // after
   using System.Collections.Concurrent;

   class C
   {
       int M(ConcurrentDictionary<int, int> d, int key, bool b)
       {
           return d.GetOrAdd(key,
                             k =>
                             {
                                 while (b)
                                 {
                                     b = false;
                                 }

                                 return k;
                             });
       }
   }
   ```

## Decisions

### Every unbraced body gets braces, whatever statement it is

The maintainer chose one rule without exceptions, as for `if` and `else`. A `using`, `lock`, or `fixed` directly in one of the same kind is braced like any other body; the nested statement stands in the column the indented layout gave it.

### An empty statement gets braces and keeps its `;`

The maintainer chose what `if (a) ;` already gives. Replacing the `;` by the braces would remove code the author wrote.

### A body stays unbraced exactly where the body of an `if` does

The maintainer chose the same conditions as for `if` and `else`: a directive stands between the header and the body, or a conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands inside the body and its group does not lie wholly inside the body. Comments never keep a body unbraced, with the one exception below. The maintainer confirmed that the second condition also covers a group that starts in front of the body, such as in the header, and ends inside it: one of the braces would stand in one branch only, and the build that compiles the other branch would fail.

### A documentation comment in an interpolation that cannot hold a line break keeps its bodies unbraced

The maintainer chose what `if` and `else` do today: in an interpolation of a non-verbatim interpolated string, in C# 10 and earlier, a body stays unbraced when the interpolation holds a documentation comment, because a separator next to the comment would be a line break and the code would no longer compile (FMT-BREAK-044). Otherwise the body gets its braces on the line, also next to an ordinary comment. This is the only exception beside the two conditions above.

### The layout of a body without braces stays

FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 stay for the bodies that get no braces. They are narrowed to those bodies, not retired: a body with a conditional directive whose group does not lie wholly inside it can still stand on its header's line, and the `while` of a `do` on the body's.

### No rule reports the bodies the formatter braces

The maintainer decided that RH5405 and RH5406 do not change. They are rules about `if` and `else`, and widening them would bring new warnings to every project that uses the analyzers, while the formatter corrects the bodies without them ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

### One requirement states the braces of every body

FMT-STRUCT-001 to FMT-STRUCT-003 are widened instead of being repeated for the seven statements, since every condition is the same.

## Alternatives considered

- **Leave a `using`, `lock`, or `fixed` directly in one of the same kind unbraced** — rejected: the maintainer chose one rule without exceptions.
- **Leave an empty statement unbraced, or replace its `;` by the braces** — rejected: the maintainer chose the result `if (a) ;` has, and the second option removes code.
- **Leave a body with a comment between the header and the body unbraced** — rejected: the comment keeps its place, so nothing is gained.
- **Declare a directive between a header and its unbraced body unsupported** — declined by the maintainer: a file with such a directive is still formatted, and the fixes on it are still offered.
- **Declare a documentation comment in an interpolation that cannot hold a line break unsupported** — declined by the maintainer: such a file is still formatted, and only the bodies in that interpolation stay unbraced.
- **Report the bodies with RH5405 and RH5406, or with rules of their own** — rejected: the maintainer decided that only the formatter braces them.
- **Retire FMT-BREAK-073 and FMT-BREAK-074** — rejected: bodies that get no braces still need the layout.
