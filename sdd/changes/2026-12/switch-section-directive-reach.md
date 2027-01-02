# A switch section whose braces could break another build is left unbraced

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-SWITCH-010 (changed: a conditional directive inside the section, an `#if` behind its last statement, or, for a section that declares a local or a label, one anywhere in the switch keeps the section unbraced), FMT-SWITCH-011 and FMT-SWITCH-014 (clarified: only compiled code triggers them) |
| Depends on | [The formatter braces the bodies of loops, `using`, `lock`, and `fixed`](brace-embedded-statements.md) |

## What

The formatter leaves a switch section unbraced in three more cases:

- An `#if`, `#elif`, `#else`, or `#endif` stands anywhere inside the section, from its first label to its last token, inner braces and argument lists included.
- The section ends in an `if` without `else`, or in a `try`, and an `#if` stands directly behind it.
- The section declares a local or a label directly, not in a block inside it, and an `#if`, `#elif`, `#else`, or `#endif` stands anywhere between the braces of the switch.

What the conditional group contains is not read. Until now, only a directive directly in front of a label or of a statement of the section kept it unbraced; that stays, for a directive of any kind. Any other directive inside a statement or a label, such as a `#pragma`, still does not keep the section unbraced. The other sections of the switch are braced as before.

The first two are conditions that already keep the body of an `if`, an `else`, or a loop unbraced (FMT-STRUCT-003). The third has no counterpart there, because such a body cannot declare anything the code around it can name.

## Why

The formatter reads one build of a file, and a conditional directive marks a place where another build has other code. That code can end the section elsewhere, or continue its last statement. The braces then broke the other build: the closing brace stood in one branch of the group only, or it cut an `else` or a `finally` off its statement, and the build no longer compiled. The code can also stand elsewhere in the switch and use a local or a label of the section, which C# scopes to the whole switch block. The braces then hid the name from it: the build no longer compiled, or, where a field has the name of the local, it compiled and used the field without any message. The formatter must not change what any build compiles.

## Visible output changes

1. Formatter — a conditional directive inside a statement of a section. What the group holds does not matter, so this also holds for a group whose code would not be harmed by the braces, such as one around whole statements in the block of an `if`. A `#pragma` there still does not count:

   ```csharp
   // input
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   if (b)
                   {
   #if DEBUG
                       N(1);
   #endif
                       N(2);
                   }
                   break;
               case 2:
                   N(
   #if X
                     1
   #else
                     2
   #endif
                     );
                   break;
               case 3:
                   if (b)
                   {
   #pragma warning disable CS0618
                       N(4);
   #pragma warning restore CS0618
                   }
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   {
                       if (b)
                       {
   #if DEBUG
                       N(1);
   #endif
                           N(2);
                       }
                   }
                   break;

               case 2:
                   {
                       N(
   #if X
                     1
   #else
                         2
   #endif
                         );
                   }
                   break;

               case 3:
                   {
                       if (b)
                       {
   #pragma warning disable CS0618
                           N(4);
   #pragma warning restore CS0618
                       }
                   }
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   if (b)
                   {
   #if DEBUG
                       N(1);
   #endif
                       N(2);
                   }
                   break;

               case 2:
                   N(
   #if X
                     1
   #else
                     2
   #endif
                     );
                   break;

               case 3:
                   {
                       if (b)
                       {
   #pragma warning disable CS0618
                           N(4);
   #pragma warning restore CS0618
                       }
                   }
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

2. Formatter — the group holds the end of the section. In a build that defines `X`, the output before does not compile:

   ```csharp
   // input
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   if (b)
   #if !X
                       N(1);
                       break;
               case 2:
   #endif
                       N(2);
                   N(3);
                   break;
               case 3:
                   N(4);
                   N(5);
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   {
                       if (b)
   #if !X
                           N(1);
                   }
                   break;

               case 2:
   #endif
                   N(2);
                   N(3);
                   break;

               case 3:
                   {
                       N(4);
                       N(5);
                   }
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   if (b)
   #if !X
                       N(1);
                   break;

               case 2:
   #endif
                   N(2);
                   N(3);
                   break;

               case 3:
                   {
                       N(4);
                       N(5);
                   }
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

3. Formatter — a conditional directive inside a label. In a build that defines `X`, the output before does not compile. Only section 1 changes:

   ```csharp
   // input
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1
   #if X
                   when b: a = b ? 3
   #endif
                   : N(1);
                   N(2);
                   break;
               case 2
   #pragma warning disable CS0618
                   : N(3);
   #pragma warning restore CS0618
                   break;
               case 3 when a
   #pragma warning disable CS0618
                   > 2:
                   N(4);
                   break;
           }
       }

       int N(int i)
       {
           return i;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1
   #if X
                   when b: a = b ? 3
   #endif
                   :
                   {
                       N(1);
                       N(2);
                   }
                   break;

               case 2
   #pragma warning disable CS0618
                   :
                   N(3);
   #pragma warning restore CS0618
                   break;

               case 3 when a
   #pragma warning disable CS0618
                           > 2:
                   {
                       N(4);
                   }
                   break;
           }
       }

       int N(int i)
       {
           return i;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1
   #if X
                   when b: a = b ? 3
   #endif
                   :
                   N(1);
                   N(2);
                   break;

               case 2
   #pragma warning disable CS0618
                   :
                   N(3);
   #pragma warning restore CS0618
                   break;

               case 3 when a
   #pragma warning disable CS0618
                           > 2:
                   {
                       N(4);
                   }
                   break;
           }
       }

       int N(int i)
       {
           return i;
       }
   }
   ```

4. Formatter — an `#if` directly behind a section that ends in a `try`, or in an `if` without `else`. In a build that defines `X`, the output before does not compile. It was not stable either: a second run put braces around the body of the `while` in section 3, because the brace of the section stood between that body and the `#if`. The output after is stable. The end of a section that ends in any other statement does not keep it unbraced:

   ```csharp
   // input
   class C
   {
       int M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   try
                   {
                       return N(1);
                   }
                   catch
                   {
                       return 0;
                   }
   #if X
                   finally
                   {
                       N(2);
                   }
   #endif
               case 2:
                   return N(3);
               case 3:
                   while (true)
                       if (b)
                           return N(4);
   #if X
                       else
                           return N(5);
   #endif
               case 4:
                   return N(6);
               case 5:
                   N(7);
                   return N(8);
           }

           return 0;
       }

       int N(int i)
       {
           return i;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       int M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   {
                       try
                       {
                           return N(1);
                       }
                       catch
                       {
                           return 0;
                       }
                   }

   #if X
                   finally
                   {
                       N(2);
                   }
   #endif

               case 2:
                   return N(3);
               case 3:
                   {
                       while (true)
                           if (b)
                           {
                               return N(4);
                           }
                   }

   #if X
                       else
                           return N(5);
   #endif

               case 4:
                   return N(6);
               case 5:
                   {
                       N(7);

                       return N(8);
                   }
           }

           return 0;
       }

       int N(int i)
       {
           return i;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       int M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   try
                   {
                       return N(1);
                   }
                   catch
                   {
                       return 0;
                   }

   #if X
                   finally
                   {
                       N(2);
                   }
   #endif

               case 2:
                   return N(3);
               case 3:
                   while (true)
                       if (b)
                       {
                           return N(4);
                       }

   #if X
                       else
                           return N(5);
   #endif

               case 4:
                   return N(6);
               case 5:
                   {
                       N(7);

                       return N(8);
                   }
           }

           return 0;
       }

       int N(int i)
       {
           return i;
       }
   }
   ```

5. Formatter — a section that declares a local or a label directly, in a switch with a conditional directive. In a build that defines `X`, the output before does not compile (CS0103 for `y`, CS0159 for `again`); with a field `y` in the class and a `break` in place of the `goto`, it compiles, and section 4 writes the field instead of the local. Whether the other build's code uses the name is not read, so the section also stays unbraced where nothing uses it. A local in a block inside the section, as in section 3, does not count:

   ```csharp
   // input
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   int y = 1;
                   N(y);
                   break;
               case 2:
                   again:
                   N(2);
                   break;
               case 3:
                   if (b)
                   {
                       int z = 3;
                       N(z);
                   }
                   break;
   #if X
               case 4:
                   y = 4;
                   N(y);
                   goto again;
   #endif
               case 5:
                   N(5);
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   {
                       int y = 1;

                       N(y);
                   }
                   break;

               case 2:
                   {
                       again:
                       N(2);
                   }
                   break;

               case 3:
                   {
                       if (b)
                       {
                           int z = 3;

                           N(z);
                       }
                   }
                   break;
   #if X
               case 4:
                   y = 4;
                   N(y);
                   goto again;
   #endif
               case 5:
                   N(5);
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(int a, bool b)
       {
           switch (a)
           {
               case 1:
                   int y = 1;

                   N(y);
                   break;

               case 2:
                   again:
                   N(2);
                   break;

               case 3:
                   {
                       if (b)
                       {
                           int z = 3;

                           N(z);
                       }
                   }
                   break;
   #if X
               case 4:
                   y = 4;
                   N(y);
                   goto again;
   #endif
               case 5:
                   N(5);
                   break;
           }
       }

       void N(int i)
       {
       }
   }
   ```

   The code of the other build can also stand directly behind the section and belong to it there. The output before does not compile with `X` (CS0103 for `z`):

   ```csharp
   // input
   class C
   {
       int M(int a)
       {
           switch (a)
           {
               case 1:
                   if (T(out var z))
                       N(1);
                   return N(2);
   #if X
                   again:
                   return N(z);
   #endif
               case 2:
                   return N(3);
               case 3:
                   N(4);
                   return N(5);
           }

           return 0;
       }

       int N(int i)
       {
           return i;
       }

       bool T(out int i)
       {
           i = 0;

           return true;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       int M(int a)
       {
           switch (a)
           {
               case 1:
                   {
                       if (T(out var z))
                       {
                           N(1);
                       }

                       return N(2);
                   }

   #if X
                   again:
                   return N(z);
   #endif

               case 2:
                   return N(3);
               case 3:
                   {
                       N(4);

                       return N(5);
                   }
           }

           return 0;
       }

       int N(int i)
       {
           return i;
       }

       bool T(out int i)
       {
           i = 0;

           return true;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       int M(int a)
       {
           switch (a)
           {
               case 1:
                   if (T(out var z))
                   {
                       N(1);
                   }

                   return N(2);
   #if X
                   again:
                   return N(z);
   #endif
               case 2:
                   return N(3);
               case 3:
                   {
                       N(4);

                       return N(5);
                   }
           }

           return 0;
       }

       int N(int i)
       {
           return i;
       }

       bool T(out int i)
       {
           i = 0;

           return true;
       }
   }
   ```

6. Code fixes — a fix leaves such a section unbraced wherever it has the formatter lay out the switch that holds it. Every fix that hands the formatter code with a whole switch in it is affected; where a fix keeps the code around it as written, the section stays as written, as before. Example, RH5205:

   ```csharp
   // input
   using System;

   class C
   {
       void M(bool a, int x)
       {
           Action f = () =>
               {
                   switch (x)
                   {
                       case 1:
                           if (a)
                           {
   #if DEBUG
                               M(a, 1);
   #endif
                               M(a, 2);
                           }
                           break;
                       case 2:
                           M(a, 3);
                           break;
                   }
               };
       }
   }
   ```

   ```csharp
   // before
   using System;

   class C
   {
       void M(bool a, int x)
       {
           Action f = () =>
                      {
                          switch (x)
                          {
                              case 1:
                                  {
                                      if (a)
                                      {
   #if DEBUG
                               M(a, 1);
   #endif
                                          M(a, 2);
                                      }
                                  }
                                  break;

                              case 2:
                                  {
                                      M(a, 3);
                                  }
                                  break;
                          }
                      };
       }
   }
   ```

   ```csharp
   // after
   using System;

   class C
   {
       void M(bool a, int x)
       {
           Action f = () =>
                      {
                          switch (x)
                          {
                              case 1:
                                  if (a)
                                  {
   #if DEBUG
                               M(a, 1);
   #endif
                                      M(a, 2);
                                  }
                                  break;

                              case 2:
                                  {
                                      M(a, 3);
                                  }
                                  break;
                          }
                      };
       }
   }
   ```

A section that already has braces keeps them (FMT-SWITCH-009, unchanged), those an earlier run of the formatter inserted included. No analyzer rule reports an unbraced section, so no diagnostic changes.

## Decisions

### The conditions of a body hold for a section

A section stays unbraced for the reasons for which the maintainer decided that the body of a statement stays unbraced: adding braces is a service of the formatter, not a duty, and what cannot be formatted safely is not formatted. A conditional directive counts wherever it stands inside the section, because each narrower check has to read the uncompiled code to know whether it ends the section.

### A section that declares a local or a label has one condition more

A section, unlike a body, shares its scope with the rest of the switch, so its braces can also break code of another build that stands outside it. The decision about bodies covers this too: what could break another build stays unbraced, by a cheap check on the cause, also where the braces would do no harm. The check is whether the section declares a local or a label directly and whether the switch holds a conditional directive.

### Only the section whose braces could break another build stays unbraced

The other sections are braced when the switch is multi-line, as they are next to a section with a directive in front of a statement today.

## Alternatives considered

- **Refuse only a group that starts or ends outside the section, or outside one of its statements** — rejected: the uncompiled branch of a group that lies wholly inside a statement can hold the end of the section as well.
- **Read the uncompiled code, and refuse only where it can end or continue the section** — rejected: a safe check would have to parse the other build (`sdd/policy.md`, *Special cases do not grow the source*).
- **Leave the whole switch unbraced** — rejected: braces around a section for which no condition holds change no build. A local or a label that compiled code of another section uses still keeps the whole switch unbraced (FMT-SWITCH-011, FMT-SWITCH-014).
- **Search the uncompiled text for the name of the local or label** — rejected: it models another build from its text, and a name found or missed there proves nothing about what that build binds.
