# The formatter braces the bodies of loops, `using`, `lock`, and `fixed`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-001 (changed: every unbraced body, not only that of `if` and `else`), FMT-STRUCT-002 (changed: the comments of every braced body), FMT-STRUCT-003 (changed: which bodies stay unbraced, for every body: next to or around a conditional directive, whatever its group holds; `if` and `else` included), FMT-STRUCT-026 (clarified: no line break in front of the `while` of a `do`), FMT-BREAK-036 (changed: names `fixed` and `do`, and braces the formatter inserts), FMT-BREAK-044 (changed: the bodies it keeps unbraced), FMT-BREAK-073 and FMT-BREAK-074 (changed: narrowed to the bodies left without braces), FMT-INDENT-004 (examples only), FMT-SWITCH-003 (changed: the braces of a loop body are the lines it counts), FMT-PIPE-013 (clarified: every wrapped body), FMT-PIPE-024 (changed: one more fact, whether an `#if` stands directly behind the root, for FMT-STRUCT-003), FMT-PIPE-026 (example only), FMT-DOC-014 (clarified: every unbraced body FMT-BREAK-044 keeps unbraced, not only that of `if` and `else`; its example), RH5403-003 (clarified: how formatting lays out an `if` on a loop's line), SHARED-BRACE-001 (clarified: why no rule reports these bodies), the non-goal of `formatter/structural-transforms.md` on these bodies (removed) |
| Depends on | [An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label](embedded-statement-lines.md) |

## What

The formatter wraps the unbraced body of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement in a block, as it already does for `if` and `else`. This holds whatever statement the body is: an `if`, another loop, an empty statement, whose `;` stays inside the block, and a `using`, `lock`, or `fixed` directly in one of the same kind.

Comments never keep such a body unbraced, apart from the documentation comment of the last case below: a comment behind the header stays behind it, one above the body or behind it goes into the block with the body, and one on its own line above the `while` of a `do` stays above the `while`. A body stays unbraced, whatever statement owns it, an `if` or `else` included, in these cases:

- A directive of any kind stands between the header and the body (item 4).
- A conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands in the header of the statement that owns the body (item 4).
- A conditional directive stands anywhere inside the body, an argument list or inner braces included (item 4).
- The body ends in an `if` without `else`, or in a `try`, and an `#if` stands directly behind it, whatever the group contains (item 9).
- The body is the `;` of a `while (…) ;`, and a conditional directive stands directly in front of the `while`, or in or in front of the statement in front of it, looking past every `while (…) ;` (item 10).
- The body stands in an interpolation that cannot hold a line break and that holds a documentation comment (item 7); it stays on its line.

For `if` and `else`, the first and the last case hold today, and the second and the third hold only for a group that lies partly inside the body and partly outside it. The rest is new for them, so some of their bodies lose the braces the formatter inserts today. Apart from the last case, an unbraced body of an `if` or `else` keeps the line breaks the author wrote in front of it, and every other one keeps the layout it has today: a line of its own, one level deeper than its owner, and the `while` of a `do` on a line of its own.

No analyzer rule changes. RH5405 and RH5406 still report only the bodies of `if` and `else`, also those the formatter leaves unbraced: a body of an `if` or `else` that items 4 and 9 leave unbraced stays reported after formatting.

## Why

An unbraced body invites the same error behind a loop header as behind an `if`: a second statement is added that only looks as if the header controlled it. The formatter braced the one and only indented the other, so two bodies with the same risk had two shapes (thoenissen/Reihitsu#2412). [The change that gave these bodies a line of their own](embedded-statement-lines.md) left the braces to this change and asked that its layout keep working for bodies that cannot be braced.

A conditional directive marks a place where another build has other code, and a body can end elsewhere there. With the `else` of a loop's inner `if` in an uncompiled branch, braces around the loop's body cut the `else` off its `if`, and the other build no longer compiles. The formatter does the same to the bodies of `if` and `else` today: there the `else` goes to the outer `if`, or the other build fails. Braces are a service of the formatter, not a duty, so where they are not safe in every build, the formatter does not add them.

## Visible output changes

Where items 1, 2, 3, 5, and 6 say that a body gets braces, they mean a body that none of items 4, 7, 9, and 10 keeps unbraced.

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

   Behind `if (a) ;`, the formatter already gives the `;` a block, and RH3102 then offers its fix, which removes an empty statement from a block (RH3102-003, unchanged). The same now holds behind the seven statements: RH3102 reports the `;` of `while (a) ;` as before, and once the document is formatted, its fix is offered there, unless item 4, 7, or 10 leaves the `;` unbraced.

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

4. Formatter — directives in the header, in front of, behind, and inside a body. A body behind a directive stays unbraced and keeps its layout, and so does a body with a conditional directive inside it, also in an argument list or inside the braces of a statement in the body; the body of an `if` or an `else` loses the braces it gets today there. A directive behind a body does not keep it unbraced, apart from the `#if` of item 9, and neither does another directive inside it, such as a `#pragma`:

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

           if (a)
               M(a,
   #if !X
                 b);
   #else
                 0);
   #endif
           else
               M(a,
   #if !X
                 b
   #else
                 0
   #endif
                 );

           if (a)
               lock (this)
               {
   #if X
                   M(a, 1);
   #endif
                   if (b > 2) M(a, 2);
               }

           while (a)
               lock (this)
               {
   #pragma warning disable CS0618
                   M(a, 3);
   #pragma warning restore CS0618
               }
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

           if (a)
               M(a,
   #if !X
                 b);
   #else
                 0);
   #endif
           else
           {
               M(a,
   #if !X
                 b
   #else
                 0
   #endif
                 );
           }

           if (a)
           {
               lock (this)
               {
   #if X
                   M(a, 1);
   #endif
                   if (b > 2)
                   {
                       M(a, 2);
                   }
               }
           }

           while (a)
               lock (this)
               {
   #pragma warning disable CS0618
                   M(a, 3);
   #pragma warning restore CS0618
               }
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

           do
           {
               a = b > 5;
           }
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

           if (a)
               M(a,
   #if !X
                 b);
   #else
                 0);
   #endif
           else
               M(a,
   #if !X
                 b
   #else
                 0
   #endif
                 );

           if (a)
               lock (this)
               {
   #if X
                   M(a, 1);
   #endif
                   if (b > 2)
                   {
                       M(a, 2);
                   }
               }

           while (a)
           {
               lock (this)
               {
   #pragma warning disable CS0618
                   M(a, 3);
   #pragma warning restore CS0618
               }
           }
       }
   }
   ```

   What the group holds does not matter. Where a statement or an `else` stands in one build only, braces would make the other build run a statement inside the body that stands behind it, as with the last statement below in a build that defines `X`:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           while (a)
               if (b)
                   M(a, b);
   #if !X
               else
   #endif
                   M(b, a);

           if (a)
               lock (this)
   #if X
                   M(a, a);
   #endif
                   M(b, b);
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, bool b)
       {
           while (a)
               if (b)
               {
                   M(a, b);
               }
   #if !X
               else
   #endif
                   M(b, a);

           if (a)
           {
               lock (this)
   #if X
                   M(a, a);
   #endif
                   M(b, b);
           }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, bool b)
       {
           while (a)
               if (b)
               {
                   M(a, b);
               }
   #if !X
               else
   #endif
                   M(b, a);

           if (a)
               lock (this)
   #if X
                   M(a, a);
   #endif
                   M(b, b);
       }
   }
   ```

   A conditional directive in the header keeps the body unbraced, whether its group ends in the header or in the body, because the header can end elsewhere in another build. The body of an `if` loses the braces it gets today there; that of its `else`, whose header is the `else` alone, keeps them. Another directive in the header, such as a `#pragma`, does not keep the body unbraced:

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

           if (a
   #if X
               && b > 4
   #endif
               ) M(a, b);
           else M(!a, b);

           while (a
   #pragma warning disable CS0618
               && b > 5
   #pragma warning restore CS0618
               ) M(a, b);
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

           if (a
   #if X
               && b > 4
   #endif
               )
           {
               M(a, b);
           }
           else
           {
               M(!a, b);
           }

           while (a
   #pragma warning disable CS0618
                  && b > 5
   #pragma warning restore CS0618
               )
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
               M(a, b);

           if (a
   #if X
               && b > 4
   #endif
               ) M(a, b);
           else
           {
               M(!a, b);
           }

           while (a
   #pragma warning disable CS0618
                  && b > 5
   #pragma warning restore CS0618
               )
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

8. Code fixes — a fix braces such a body wherever it lays out the code that holds the body as formatting the document lays it out, as it braces the body of an `if` there today. A fix does so with everything it hands to the formatter, apart from the parts it keeps with their own code; and a part that cannot keep its lines, such as a lambda whose brace would otherwise start left of the statement, is laid out as formatting lays it out too (FMT-PIPE-035, unchanged). Where a fix keeps the code around the body as written, the body stays as written. Examples, not a complete list: RH3202, RH5205, and RH7101 format all of the code they lay out, and RH5102, RH5303, RH5305, and RH5404 brace a body in a part that cannot keep its lines; RH5113, which only moves a semicolon, and RH5405, which moves the body it braces as written, leave a loop's body inside that code alone. A body that formatting leaves unbraced, by items 4, 7, 9, and 10, stays unbraced as well where a fix has the formatter lay it out. The fixes of RH5405, RH5406, and RH5407 brace the body of an `if` or `else` themselves, and SHARED-BRACE-003, unchanged, states when they are not offered, so they can brace a body that formatting leaves unbraced. Example, RH5205:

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

9. Formatter — an `#if` directly behind a body that ends in an `if` without `else`, or in a `try`. The body stays unbraced, so that an `else`, a `catch`, or a `finally` in the group keeps its statement in every build. For the seven statements this is today's output; the body of an `if` or an `else` loses the braces it gets today. The body of the inner `if` ends in neither statement and is braced as before:

   ```csharp
   // input
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs)
               if (x > 0)
                   M(xs, a);
   #if X
               else
                   a = false;
   #endif

           if (a)
               if (xs.Length > 1)
                   M(xs, a);
   #if X
               else
                   a = false;
   #endif

           while (a)
               try
               {
                   M(xs, a);
               }
               catch (System.IO.IOException)
               {
               }
   #if X
               finally
               {
                   a = false;
               }
   #endif
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs)
               if (x > 0)
               {
                   M(xs, a);
               }
   #if X
               else
                   a = false;
   #endif

           if (a)
           {
               if (xs.Length > 1)
               {
                   M(xs, a);
               }
           }
   #if X
               else
                   a = false;
   #endif

           while (a)
               try
               {
                   M(xs, a);
               }
               catch (System.IO.IOException)
               {
               }
   #if X
               finally
               {
                   a = false;
               }
   #endif
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs)
               if (x > 0)
               {
                   M(xs, a);
               }
   #if X
               else
                   a = false;
   #endif

           if (a)
               if (xs.Length > 1)
               {
                   M(xs, a);
               }
   #if X
               else
                   a = false;
   #endif

           while (a)
               try
               {
                   M(xs, a);
               }
               catch (System.IO.IOException)
               {
               }
   #if X
               finally
               {
                   a = false;
               }
   #endif
       }
   }
   ```

   Where the inner `if` stands on the line of an `if`, it stays there, because the formatter keeps the line breaks in front of an unbraced body of an `if` or `else`. What the group holds does not matter, so code that continues nothing keeps the body unbraced too, whether or not the build compiles it:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           if (a) if (b) b = false;
   #if !X
           a = b;
   #endif
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, bool b)
       {
           if (a)
           {
               if (b)
               {
                   b = false;
               }
           }
   #if !X

           a = b;
   #endif
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, bool b)
       {
           if (a) if (b)
               {
                   b = false;
               }
   #if !X

           a = b;
   #endif
       }
   }
   ```

   The other side: an `#if` behind a body that ends in neither statement does not keep it unbraced:

   ```csharp
   // input
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs)
               M(xs, a);
   #if X
           a = false;
   #endif

           while (a)
               if (xs.Length > 1)
                   M(xs, a);
               else
                   a = false;
   #if X
           M(xs, a);
   #endif
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs)
               M(xs, a);
   #if X
           a = false;
   #endif

           while (a)
               if (xs.Length > 1)
               {
                   M(xs, a);
               }
               else
               {
                   a = false;
               }
   #if X
           M(xs, a);
   #endif
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int[] xs, bool a)
       {
           foreach (var x in xs)
           {
               M(xs, a);
           }
   #if X
           a = false;
   #endif

           while (a)
           {
               if (xs.Length > 1)
               {
                   M(xs, a);
               }
               else
               {
                   a = false;
               }
           }
   #if X
           M(xs, a);
   #endif
       }
   }
   ```

   A blank line the author wrote between such a body and the directive behind it is written behind the directive once the body gets braces, as for the body of an `if` today:

   ```csharp
   // input
   class C
   {
       void M(bool a)
       {
           while (a) a = false;

   #if X
           M(a);
   #endif
           M(a);
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a)
       {
           while (a)
               a = false;

   #if X
           M(a);
   #endif
           M(a);
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a)
       {
           while (a)
           {
               a = false;
           }
   #if X
           M(a);
   #endif

           M(a);
       }
   }
   ```

   An `#else` or `#endif` behind the body, of a group that starts in front of it, does not count, because no build holds both the body and the other branch. It does not keep the body unbraced, whatever statement owns it; for `if` and `else` this is today's output:

   ```csharp
   // input
   class C
   {
       void M(bool a, int[] xs)
       {
   #if !X
           foreach (var x in xs)
               if (x > 0)
                   M(a, xs);
   #else
           M(a, xs);
   #endif

           a = xs.Length > 0;

   #if !X
           if (a)
               if (xs.Length > 1)
                   M(a, xs);
   #else
           M(a, xs);
   #endif
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool a, int[] xs)
       {
   #if !X
           foreach (var x in xs)
               if (x > 0)
               {
                   M(a, xs);
               }
   #else
           M(a, xs);
   #endif

           a = xs.Length > 0;

   #if !X
           if (a)
           {
               if (xs.Length > 1)
               {
                   M(a, xs);
               }
           }
   #else
           M(a, xs);
   #endif
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool a, int[] xs)
       {
   #if !X
           foreach (var x in xs)
           {
               if (x > 0)
               {
                   M(a, xs);
               }
           }
   #else
           M(a, xs);
   #endif

           a = xs.Length > 0;

   #if !X
           if (a)
           {
               if (xs.Length > 1)
               {
                   M(a, xs);
               }
           }
   #else
           M(a, xs);
   #endif
       }
   }
   ```

   A further group that starts behind the `#endif` of such a group stands behind the body, so the body stays unbraced.

10. Formatter — the `;` of a `while (…) ;` with a conditional directive directly in front of the `while`, or in or in front of the statement that stands in front of it. In another build the `while` can be the footer of a `do`, which takes no body, so the `;` stays unbraced and keeps today's layout. With no such directive, and behind the header of any other statement, the `;` gets braces unless item 4 or 7 keeps it unbraced:

    ```csharp
    // input
    class C
    {
        bool Next()
        {
            return false;
        }

        void M()
        {
    #if X
            do
    #endif
                Next();
            while (Next());

    #if X
            Next();
    #endif
            while (Next()) ;

    #if X
            Next();
    #endif
            for (; Next();) ;
            Next();
            while (Next()) ;
        }
    }
    ```

    ```csharp
    // before
    class C
    {
        bool Next()
        {
            return false;
        }

        void M()
        {
    #if X
            do
    #endif
            Next();

            while (Next())
                ;

    #if X
            Next();
    #endif
            while (Next())
                ;

    #if X
            Next();
    #endif
            for (; Next();)
                ;
            Next();

            while (Next())
                ;
        }
    }
    ```

    ```csharp
    // after
    class C
    {
        bool Next()
        {
            return false;
        }

        void M()
        {
    #if X
            do
    #endif
            Next();

            while (Next())
                ;

    #if X
            Next();
    #endif
            while (Next())
                ;

    #if X
            Next();
    #endif
            for (; Next();)
            {
                ;
            }

            Next();

            while (Next())
            {
                ;
            }
        }
    }
    ```

    A further `while (…) ;` in front does not hide the statement with the directive, since nested `do` have their footers one behind the other. Both `while` below keep today's layout; behind a statement without a directive, both get braces:

    ```csharp
    // input
    class C
    {
        bool Next()
        {
            return false;
        }

        void Step()
        {
        }

        void M()
        {
    #if X
            do
                do
    #endif
                    Step();
            while (Next());
            while (Next());

            Step();
            while (Next()) ;
            while (Next()) ;
        }
    }
    ```

    ```csharp
    // before
    class C
    {
        bool Next()
        {
            return false;
        }

        void Step()
        {
        }

        void M()
        {
    #if X
            do
                do
    #endif
            Step();

            while (Next())
                ;

            while (Next())
                ;

            Step();

            while (Next())
                ;

            while (Next())
                ;
        }
    }
    ```

    ```csharp
    // after
    class C
    {
        bool Next()
        {
            return false;
        }

        void Step()
        {
        }

        void M()
        {
    #if X
            do
                do
    #endif
            Step();

            while (Next())
                ;

            while (Next())
                ;

            Step();

            while (Next())
            {
                ;
            }

            while (Next())
            {
                ;
            }
        }
    }
    ```

## Decisions

### Every unbraced body gets braces, whatever statement it is

The maintainer chose one rule without exceptions, as for `if` and `else`. A `using`, `lock`, or `fixed` directly in one of the same kind is braced like any other body; the nested statement stands in the column the indented layout gave it.

### An empty statement gets braces and keeps its `;`

The maintainer chose what `if (a) ;` already gives. Replacing the `;` by the braces would remove code the author wrote.

### A body stays unbraced where a directive can break its braces

The maintainer chose one rule for every statement that owns a body, `if` and `else` included, although it changes today's output for these two. A body stays unbraced when one of these holds, and together with the decision on documentation comments below the list is complete:

1. A directive stands between the header and the body.
2. An `#if`, `#elif`, `#else`, or `#endif` stands in the header of the statement that owns the body.
3. An `#if`, `#elif`, `#else`, or `#endif` stands anywhere inside the body, an argument list or an inner `{ }` included.
4. The body ends in an `if` without `else`, or in a `try`, and an `#if` follows directly behind it, whatever that `#if` contains. An `#else` or `#endif` behind the body, of a group that starts in front of it, does not count, because no build holds both the body and the other branch.
5. The body is the `;` of a `while (…) ;`, and a conditional directive stands directly in front of that `while` or in the statement in front of it, because the `while` could belong to a `do` in another build. A directive that leads that statement counts, since the `do` would stand there, and the condition looks past every `while (…) ;` in front, since each can be the footer of a nested `do`.

Comments never keep a body unbraced, apart from the documentation comment below. An `#if` behind a body that ends in neither an `if` without `else` nor a `try` does not keep it unbraced.

This replaces earlier answers of the same run, which read what the uncompiled code contains: a `;` or a `}` inside the body, and uncompiled code behind it. A conditional group wholly inside a body, such as one around an argument, got braces around it by those answers and today for `if` and `else`; now the body stays unbraced.

### What cannot be formatted safely is not formatted

The maintainer answered the question about a directive in the header with a principle: adding braces is a service of the formatter, not a duty. A body whose braces could change or break another build stays unbraced, for every owner, and a further shape of this kind needs no question of its own. It is refused by a cheap check on its cause, also where the braces would do no harm in some of the refused bodies, as behind a header whose conditional group only adds an operand.

### A documentation comment in an interpolation that cannot hold a line break keeps its bodies unbraced

The maintainer chose what `if` and `else` do today: in an interpolation of a non-verbatim interpolated string, in C# 10 and earlier, a body stays unbraced when the interpolation holds a documentation comment, because a separator next to the comment would be a line break and the code would no longer compile (FMT-BREAK-044). Otherwise the body gets its braces on the line, also next to an ordinary comment. No other comment keeps a body unbraced.

### The layout of a body without braces stays

FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 stay for the bodies that get no braces. They are narrowed to those bodies, not retired: a body that a conditional directive keeps unbraced can still stand on its header's line, and the `while` of a `do` on the body's.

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
- **Leave the bodies next to a conditional directive unbraced for the seven statements only** — declined by the maintainer: braces around the body of an `if` or `else` change the other build in the same way.
- **Brace a body behind a header with a conditional directive, or leave only an empty body unbraced there** — rejected: the first breaks another build whose header ends earlier, and the second misses the case where that build has another statement in place of the header.
- **Read the uncompiled code, and refuse only where it can end or continue the body** — rejected: every such check missed bodies that end elsewhere in another build, and a safe one would have to parse that build.
- **Declare a conditional group inside an unbraced body unsupported** — declined by the maintainer: such a file is still formatted, and only the body stays unbraced.
- **Brace these bodies and accept the other build** — rejected: the formatter must not change what any build compiles.
- **Report the bodies with RH5405 and RH5406, or with rules of their own** — rejected: the maintainer decided that only the formatter braces them.
- **Retire FMT-BREAK-073 and FMT-BREAK-074** — rejected: bodies that get no braces still need the layout.
