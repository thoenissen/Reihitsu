# The single fixes of chained members give the same result in any order

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007 (changed: *The line begins with a member* and *Where the separated code starts* are read on the line where the changed member's chain starts; examples added), SHARED-EMPTY-006 (changed: the column of what the removal puts at the start of a line comes from that line), SHARED-EMPTY-011 (changed: withheld only where that line does not begin with a member; examples added), RH3202-002 and RH5417-003 (changed: the wrapped-initializer example; wording follows SHARED-FIX-007), SHARED-GETONLY-008, RH5110-006, and FMT-STRUCT-018 (wording follows SHARED-FIX-007; no change of their own) |

## What

The code fixes that give the member they change lines of its own (SHARED-FIX-007, *Shared line*) decide whether to separate it from the members on its lines by the line where its chain starts, no longer by the line on which the member itself starts. A member that starts on the last line of the member in front of it — behind its expression body, its wrapped initializer, the closing brace of its body, the closing line of its multi-line string literal, or a member nested in it — belongs to that member's chain, and the line on which that member starts decides, followed back member by member until a line begins with a member or with other code. Where that line begins with a member, the fix gives the changed member its own lines, in the column of that line, and starts the next member on the next line; where it begins with other code, such as the header of a type or namespace written on one line, the members stay where they are, as today.

The fixes of RH5412 to RH5416 and RH5418 read the same line: the column they give to what the semicolon's removal puts at the start of a line comes from it (SHARED-EMPTY-006), and they are withheld only where it does not begin with a member (SHARED-EMPTY-011).

The fixes this reaches are every fix that formats a member on lines of its own: RH2001, RH3202, RH3203, RH3205, RH3206, RH3207, RH3209, RH3210, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412, RH5413, RH5414, RH5415, RH5416, RH5417, RH5418, and RH5419. The attribute-placement fixes (SHARED-ATTR-026) already separate on any line and do not change.

## Why

The condition was read on the line of the changed member in the document the fix is applied to. For chained members, that line begins with a member only once the fix of the member in front has run, so the single fixes gave different results in different orders: applied top to bottom, they separated every member, as Fix All does; applied in another order, a member stayed behind the one in front of it, laid out in a column no formatter gives it, with no diagnostic left to fix it (thoenissen/Reihitsu#2192). The line on which the chain starts is the same in every order, and it gives the column that formatting the document gives every member of the chain, so every order of the single fixes now gives the result of Fix All, for every chain that starts on a line that begins with a member. A chain that starts on the header of a type written on one line keeps today's result; such a type is rare, and RH5404 reports it.

## Visible output changes

1. A member behind the end of the member in front of it, for RH3202 and every other fix listed above; the fix on `Q`, applied first:

   ```csharp
   // input
   class C
   {
       int P()
           => 1; int Q()
           => 2; int R() => 3;
   }
   ```

   ```csharp
   // before
   class C
   {
       int P()
           => 1; int Q()
                 {
                     return 2;
                 } int R() => 3;
   }
   ```

   ```csharp
   // after
   class C
   {
       int P()
           => 1;
       int Q()
       {
           return 2;
       }
       int R() => 3;
   }
   ```

   The fixes on `R` and then `P` gave, before, a result in which `Q`'s body and `R` stayed in their old columns, with no diagnostic left; after, they give the result of Fix All:

   ```csharp
   // before
   class C
   {
       int P()
       {
           return 1;
       }
       int Q()
                 {
                     return 2;
                 } int R()
                   {
                       return 3;
                   }
   }
   ```

   ```csharp
   // after
   class C
   {
       int P()
       {
           return 1;
       }
       int Q()
       {
           return 2;
       }
       int R()
       {
           return 3;
       }
   }
   ```

2. A member behind the continuation of a sibling's wrapped initializer, for RH3202 (RH5417 alike):

   ```csharp
   // input
   class C
   {
       int _a = Compute(1,
                        2); int Get() => _a;

       static int Compute(int a, int b)
       {
           return a;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       int _a = Compute(1,
                        2); int Get()
                            {
                                return _a;
                            }

       static int Compute(int a, int b)
       {
           return a;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       int _a = Compute(1,
                        2);
       int Get()
       {
           return _a;
       }

       static int Compute(int a, int b)
       {
           return a;
       }
   }
   ```

3. A member behind the closing brace of a sibling's body, behind the closing line of a sibling's raw string literal, and behind a member nested in a sibling, for RH3202:

   ```csharp
   // input
   class C
   {
       void P()
       {
       } int Q() => 2;

       string _s = """
           a
           """; int R() => 3;

       class D
       {
           int _x; } int S() => 4;
   }
   ```

   ```csharp
   // before
   class C
   {
       void P()
       {
       } int Q()
         {
             return 2;
         }

       string _s = """
           a
           """; int R()
                {
                    return 3;
                }

       class D
       {
           int _x; } int S()
                     {
                         return 4;
                     }
   }
   ```

   ```csharp
   // after
   class C
   {
       void P()
       {
       }
       int Q()
       {
           return 2;
       }

       string _s = """
           a
           """;
       int R()
       {
           return 3;
       }

       class D
       {
           int _x; }
       int S()
       {
           return 4;
       }
   }
   ```

4. A generic method behind the continuation of a sibling's initializer, for RH5110:

   ```csharp
   // input
   class C
   {
       int _a = 1
           + 2; void P<U>() where U : struct
       {
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       int _a = 1
           + 2; void P<U>()
                    where U : struct
                {
                }
   }
   ```

   ```csharp
   // after
   class C
   {
       int _a = 1
           + 2;
       void P<U>()
           where U : struct
       {
       }
   }
   ```

5. An empty class behind the closing brace of a sibling, for RH5412 (RH5413, RH5414, RH5415, RH5416, and RH5418 alike): without a semicolon behind the braces, the class is now separated; with a comment between the braces and the semicolon and a member behind the semicolon, the fix, withheld before, is now offered:

   ```csharp
   // input
   namespace N
   {
       class B
       {
           int _x;
       } class A
       {
       } // note
       ; class E;

       class F
       {
           int _y;
       } class G
       {
       }
   }
   ```

   ```csharp
   // before: no fix offered for A; the fix for G gives
   namespace N
   {
       class B
       {
           int _x;
       } class A
       {
       } // note
       ; class E;

       class F
       {
           int _y;
       } class G;
   }
   ```

   ```csharp
   // after
   namespace N
   {
       class B
       {
           int _x;
       }
       class A; // note
       class E;

       class F
       {
           int _y;
       }
       class G;
   }
   ```

Unchanged, on the other side of the boundary: a chain that starts on the header of a type or namespace written on one line (no separation, and SHARED-EMPTY-011 still withholds the empty-type fixes there), and a member whose line begins with the tail of a comment that started on the line above, in front of the member — the token behind the tail is the member's own, so the line is not followed further. SHARED-FIX-007 shows both.

## Decisions

### The line where the chain starts decides

The maintainer chose to give a chained member its own lines in the column of the line where the chain's first member starts, and to move the next member to the next line, so every order of the single fixes gives the Fix All result; a chain that starts on a one-line type header stays as today (answer B to the shape question of the run).

### The empty-type fixes follow the same line

Pending the maintainer's answer: the fixes of RH5412 to RH5416 and RH5418 take the column, and decide whether to withhold, on the same line as every other member fix (visible output change 5).

## Alternatives considered

- **Leave the order dependence** — rejected by the maintainer: a user who applies the single fixes out of document order is left with a member in a column the formatter does not give it and no diagnostic to correct it.
- **Report the member left behind with a new rule** — rejected: it needs a new diagnostic for a layout the existing fixes can produce directly.
- **Withhold the fix on a chained member until the member in front is fixed** — rejected: it takes fixes away and makes Fix All correct only the first member of a chain in one application, against the purpose of SHARED-FIX-002.
- **Decide the condition on the document without the text of the other pending fixes**, as the issue proposed — rejected: a single fix does not know which other fixes are pending, and on the original document the changed member's line does not begin with a member either.
- **State the chain rule as a new requirement beside SHARED-FIX-007** — rejected: it would state the same decision twice; the condition is rewritten where it is stated.
- **Keep SHARED-EMPTY-011 on the changed member's own line** — the empty-type fixes would then stay withheld behind a sibling's closing brace while every other member fix separates there; asked as an output question rather than decided here.
