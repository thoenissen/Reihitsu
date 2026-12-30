# The formatter braces the bodies of loops, `using`, `lock`, and `fixed`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-STRUCT-001 (changed: every unbraced body, not only that of `if` and `else`), FMT-STRUCT-002 (changed: the comments of every braced body), FMT-STRUCT-003 (changed: which bodies stay unbraced, for every body; disabled text inside or behind a body as two new conditions, also for `if` and `else`), FMT-STRUCT-026 (clarified: no line break in front of the `while` of a `do`), FMT-BREAK-036 (changed: names `fixed` and `do`, and braces the formatter inserts), FMT-BREAK-044 (changed: the bodies it keeps unbraced), FMT-BREAK-073 and FMT-BREAK-074 (changed: narrowed to the bodies left without braces), FMT-INDENT-004 (examples only), FMT-SWITCH-003 (changed: the braces of a loop body are the lines it counts), FMT-PIPE-013 (clarified: every wrapped body), FMT-PIPE-024 (changed: one more fact, whether disabled text of a later conditional group follows the root, for FMT-STRUCT-003), FMT-PIPE-026 (example only), FMT-DOC-014 (clarified: every unbraced body FMT-BREAK-044 keeps unbraced, not only that of `if` and `else`; its example), RH5403-003 (clarified: how formatting lays out an `if` on a loop's line), SHARED-BRACE-001 (clarified: why no rule reports these bodies), the non-goal of `formatter/structural-transforms.md` on these bodies (removed) |
| Depends on | [An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label](embedded-statement-lines.md) |

## What

The formatter wraps the unbraced body of a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement in a block, as it already does for `if` and `else`. This holds whatever statement the body is: an `if`, another loop, an empty statement, whose `;` stays inside the block, and a `using`, `lock`, or `fixed` directly in one of the same kind.

Comments never keep such a body unbraced, apart from the documentation comment of the last case below: a comment behind the header stays behind it, one above the body or behind it goes into the block with the body, and one on its own line above the `while` of a `do` stays above the `while`. A body stays unbraced, whatever statement owns it, an `if` or `else` included, in these cases:

- A directive stands between the header and the body (item 4).
- A conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands inside the body and its group does not lie wholly inside the body: the group ends behind the body, or starts in front of it, for example in the header, and ends inside it (item 4).
- The body ends in an `if` without `else`, or in a `try`, and uncompiled code stands right behind it, unless that code is another branch of a conditional group whose `#if` stands in front of the body (item 9).
- Uncompiled code inside the body, outside any braces inside it, contains a `;` or a `}` (item 10).
- The body stands in an interpolation that cannot hold a line break and that holds a documentation comment (item 7); it stays on its line.

The first, second, and last case hold for `if` and `else` today. The third and the fourth are new for them too, so some of their bodies lose the braces the formatter inserts today. Apart from the last case, an unbraced body of an `if` or `else` keeps the line breaks the author wrote in front of it, and every other one keeps the layout it has today: a line of its own, one level deeper than its owner, and the `while` of a `do` on a line of its own.

No analyzer rule changes. RH5405 and RH5406 still report only the bodies of `if` and `else`, also those the formatter leaves unbraced: a body of an `if` or `else` that items 9 and 10 leave unbraced stays reported after formatting.

## Why

An unbraced body invites the same error behind a loop header as behind an `if`: a second statement is added that only looks as if the header controlled it. The formatter braced the one and only indented the other, so two bodies with the same risk had two shapes (thoenissen/Reihitsu#2412). [The change that gave these bodies a line of their own](embedded-statement-lines.md) left the braces to this change and asked that its layout keep working for bodies that cannot be braced.

Uncompiled code is code of another build, in which a body can end elsewhere. With the `else` of a loop's inner `if` in an uncompiled branch, braces around the loop's body cut the `else` off its `if`, and the other build no longer compiles. The formatter does the same to the bodies of `if` and `else` today: there the `else` goes to the outer `if`, or the other build fails.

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

8. Code fixes — a fix braces such a body wherever it lays out the code that holds the body as formatting the document lays it out, as it braces the body of an `if` there today. A fix does so with everything it hands to the formatter, apart from the parts it keeps with their own code; and a part that cannot keep its lines, such as a lambda whose brace would otherwise start left of the statement, is laid out as formatting lays it out too (FMT-PIPE-035, unchanged). Where a fix keeps the code around the body as written, the body stays as written. Examples, not a complete list: RH3202, RH5205, and RH7101 format all of the code they lay out, and RH5102, RH5303, RH5305, and RH5404 brace a body in a part that cannot keep its lines; RH5113, which only moves a semicolon, and RH5405, which moves the body it braces as written, leave a loop's body inside that code alone. A body that formatting leaves unbraced, by items 4, 7, 9, and 10, the fixes leave unbraced too. Example, RH5205:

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

9. Formatter — uncompiled code behind a body that ends in an `if` without `else`, or in a `try`. The body stays unbraced, so that an `else`, a `catch`, or a `finally` there keeps its statement. For the seven statements this is today's output; the body of an `if` or an `else` loses the braces it gets today. The body of the inner `if` ends in neither statement and is braced as before:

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

   Where the inner `if` stands on the line of an `if`, it stays there, because the formatter keeps the line breaks in front of an unbraced body of an `if` or `else`:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           if (a) if (b) b = false;
   #if X
           else a = b;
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
   #if X
           else a = b;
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
   #if X
           else a = b;
   #endif
       }
   }
   ```

   What the uncompiled code holds does not matter, and it also counts in a later branch behind a compiled one. The other side: a body that ends in neither statement gets braces, also with uncompiled code behind it:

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

   A body in one branch of a conditional group whose `#if` stands in front of the statement that owns it gets braces, for every owner, because no build holds both the body and the other branch. For `if` and `else` this is today's output:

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

10. Formatter — uncompiled code inside a body, outside any braces inside it, that contains a `;` or a `}`, whatever that code is. It can end the body earlier in the other build, so the body stays unbraced. For the seven statements this is today's output; the body of an `if` or an `else` loses the braces it gets today:

    ```csharp
    // input
    class C
    {
        void M(bool a, int b)
        {
            while (a)
                lock (this)
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);

            if (a)
                lock (this)
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);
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
                lock (this)
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);

            if (a)
            {
                lock (this)
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);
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
                lock (this)
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);

            if (a)
                lock (this)
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);
        }
    }
    ```

    A `}` without a `;`, as in an empty block, does the same:

    ```csharp
    // input
    class C
    {
        void M(bool a, int b)
        {
            while (a)
                lock (this)
    #if X
                {
                }
    #endif
                M(a, 1);

            if (a)
                lock (this)
    #if X
                {
                }
    #endif
                M(a, 2);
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
                lock (this)
    #if X
                {
                }
    #endif
                    M(a, 1);

            if (a)
            {
                lock (this)
    #if X
                {
                }
    #endif
                    M(a, 2);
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
                lock (this)
    #if X
                {
                }
    #endif
                    M(a, 1);

            if (a)
                lock (this)
    #if X
                {
                }
    #endif
                    M(a, 2);
        }
    }
    ```

    The formatter does not read what the `;` or the `}` ends, so an uncompiled argument that contains a `}` keeps the body unbraced as well:

    ```csharp
    // input
    class C
    {
        void M(int[] v, bool a = true)
        {
            while (a)
                M(
    #if X
                  new[] { 1 }
    #else
                  v
    #endif
                  );

            if (a)
                M(
    #if X
                  new[] { 1 }
    #else
                  v
    #endif
                  );
        }
    }
    ```

    ```csharp
    // before
    class C
    {
        void M(int[] v, bool a = true)
        {
            while (a)
                M(
    #if X
                  new[] { 1 }
    #else
                  v
    #endif
                  );

            if (a)
            {
                M(
    #if X
                  new[] { 1 }
    #else
                  v
    #endif
                  );
            }
        }
    }
    ```

    ```csharp
    // after
    class C
    {
        void M(int[] v, bool a = true)
        {
            while (a)
                M(
    #if X
                  new[] { 1 }
    #else
                  v
    #endif
                  );

            if (a)
                M(
    #if X
                  new[] { 1 }
    #else
                  v
    #endif
                  );
        }
    }
    ```

    The other side: with neither character, or inside braces inside the body, the uncompiled code does not keep the body unbraced:

    ```csharp
    // input
    class C
    {
        void M(bool a, int b)
        {
            while (a)
                M(a,
    #if X
                  1
    #else
                  0
    #endif
                  );

            while (a)
                lock (this)
                {
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);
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
                M(a,
    #if X
                  1
    #else
                  0
    #endif
                  );

            while (a)
                lock (this)
                {
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);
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
            {
                M(a,
    #if X
                  1
    #else
                  0
    #endif
                  );
            }

            while (a)
            {
                lock (this)
                {
    #if X
                    M(a, 1);
    #endif
                    M(a, 2);
                }
            }
        }
    }
    ```

## Decisions

### Every unbraced body gets braces, whatever statement it is

The maintainer chose one rule without exceptions, as for `if` and `else`. A `using`, `lock`, or `fixed` directly in one of the same kind is braced like any other body; the nested statement stands in the column the indented layout gave it.

### An empty statement gets braces and keeps its `;`

The maintainer chose what `if (a) ;` already gives. Replacing the `;` by the braces would remove code the author wrote.

### A body stays unbraced where the body of an `if` does

The maintainer chose the same conditions for every body. Two of them hold for `if` and `else` today: a directive stands between the header and the body, or a conditional directive (`#if`, `#elif`, `#else`, `#endif`) stands inside the body and its group does not lie wholly inside the body. Comments never keep a body unbraced, with the exception of the documentation comment in an interpolation below. The maintainer confirmed that the second condition also covers a group that starts in front of the body, such as in the header, and ends inside it: one of the braces would stand in one branch only, and the build that compiles the other branch would fail. The next decision adds two conditions, for `if` and `else` as well.

### Uncompiled code that can end or continue a body keeps it unbraced

The maintainer chose two further conditions, for every statement that owns a body, `if` and `else` included, although both change today's output for these two:

- A body that ends in an `if` without `else`, or in a `try`, stays unbraced when uncompiled code stands right behind it, so that an `else`, a `catch`, or a `finally` there keeps its statement. A body that ends in neither gets braces, also with uncompiled code behind it. The reason also decides a group whose compiled branch stands right behind the body: in the build that compiles the other branch, that branch stands there, so its uncompiled code counts. A body in one branch of a group whose `#if` stands in front of the statement that owns it gets braces: no build holds both the body and the other branch. The same reason decides a group whose `#if` stands in the header.
- A body stays unbraced when uncompiled code inside it, outside any braces inside it, contains a `;` or a `}`, whatever that code is. With neither, as in the argument `1`, a conditional group wholly inside the body still gets braces around it.

The formatter looks only for the uncompiled code and these two characters, not for what the other build makes of them, so a few bodies stay unbraced that braces would not harm, such as one with an initializer in an uncompiled argument.

### A documentation comment in an interpolation that cannot hold a line break keeps its bodies unbraced

The maintainer chose what `if` and `else` do today: in an interpolation of a non-verbatim interpolated string, in C# 10 and earlier, a body stays unbraced when the interpolation holds a documentation comment, because a separator next to the comment would be a line break and the code would no longer compile (FMT-BREAK-044). Otherwise the body gets its braces on the line, also next to an ordinary comment. No other comment keeps a body unbraced.

### The layout of a body without braces stays

FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 stay for the bodies that get no braces. They are narrowed to those bodies, not retired: a body that a conditional directive or uncompiled code keeps unbraced can still stand on its header's line, and the `while` of a `do` on the body's.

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
- **Leave the bodies of items 9 and 10 unbraced for the seven statements only** — declined by the maintainer: braces around the body of an `if` or `else` change the other build in the same way.
- **Count a `}` only where it ends a statement** — rejected: a check of the code around the `}` still braced bodies that end earlier in the other build, and a safe one would have to parse the uncompiled code.
- **Brace these bodies and accept the other build** — rejected: the formatter must not change what any build compiles.
- **Report the bodies with RH5405 and RH5406, or with rules of their own** — rejected: the maintainer decided that only the formatter braces them.
- **Retire FMT-BREAK-073 and FMT-BREAK-074** — rejected: bodies that get no braces still need the layout.
