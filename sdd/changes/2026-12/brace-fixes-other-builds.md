# The brace fixes are withheld next to a conditional directive

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-BRACE-004 (new), SHARED-BRACE-002 (changed: names SHARED-BRACE-004), SHARED-BRACE-003 (changed: conditional directives inside the body move to SHARED-BRACE-004), SHARED-FIX-008 (example only) |
| Depends on | [The formatter braces the bodies of loops, `using`, `lock`, and `fixed`](brace-embedded-statements.md) |

## What

The code fixes of RH5405, RH5406, and RH5407, which wrap the body of an `if` or `else` in braces, are no longer offered where the formatter leaves such a body unbraced because of a conditional directive (`#if`, `#elif`, `#else`, `#endif`):

- one stands in the header of the `if` or `else` that owns the body;
- one stands anywhere inside the body;
- an `#if` stands directly behind a body that ends in an `if` without `else`, or in a `try`.

What the conditional group contains does not matter. The diagnostics stay reported, and the results of the fixes that are still offered do not change.

## Why

A code fix must not break or change any build of the file (SHARED-FIX-003). Behind a body that ends in an `if` or a `try`, an `#if` can hold the `else`, `catch`, or `finally` that continues it in another build; the closing brace of the fix cut it off, so the `else` went to the outer `if`, or that build no longer compiled. A conditional directive in the header or inside the body does the same damage at the other brace, or moves the end of the body. The formatter stopped bracing all of these bodies with the change this one depends on; the fixes still did.

## Visible output changes

Each input is reported before and after the change. *Before* is the output of `main`; *after*, no code fix is offered, neither alone nor with Fix All.

1. RH5406 (Braces must not be omitted from multi-line child statements) — an `#if` directly behind a body that ends in an `if` without `else`. In a build with `X`, the `else` changed its `if`:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           if (a)
               if (b)
               {
                   M(a, b);
               }
   #if X
               else
               {
                   M(b, a);
               }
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
                   M(a, b);
               }
           }
   #if X
               else
               {
                   M(b, a);
               }
   #endif
       }
   }
   ```

   After: no code fix is offered.

2. RH5407 (Use braces consistently) — an `#if` directly behind a body that ends in a `try`. A build with `X` no longer compiled. RH5406 behaves alike on such a body:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           if (a)
               try
               {
                   M(a, b);
               }
               catch (System.IO.IOException)
               {
               }
   #if X
               finally
               {
                   M(b, b);
               }
   #endif
           else
           {
               M(b, a);
           }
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
               try
               {
                   M(a, b);
               }
               catch (System.IO.IOException)
               {
               }
           }
   #if X
               finally
               {
                   M(b, b);
               }
   #endif
           else
           {
               M(b, a);
           }
       }
   }
   ```

   After: no code fix is offered.

3. RH5405 (Braces must not be omitted) — the same on one line. The body of the inner `if` keeps its fix:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           if (a)
               if (b) M(a, b);
   #if X
               else M(b, a);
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
                   M(a, b);
               }
           }
   #if X
               else M(b, a);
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
           if (a)
               if (b)
               {
                   M(a, b);
               }
   #if X
               else M(b, a);
   #endif
       }
   }
   ```

   With both `if` statements on one line, `if (a) if (b) M(a, b);`, in front of the same group, *before* is the same as above, reached in two steps. After, no code fix is offered for either body: SHARED-BRACE-004 withholds it for the body of `if (a)`, and SHARED-BRACE-003 for the body of `if (b)`, which has `if (a)` in front of it on its line; until now, the fix for the outer body moved `if (b)` onto its own line first.

4. RH5406 — a conditional group wholly inside the body. In a build with `X`, `M(b, a);` always ran and then depended on `a`:

   ```csharp
   // input
   class C
   {
       void M(bool a, bool b)
       {
           if (a)
               if (b)
                   M(a, b);
   #if !X
               else
   #endif
                   M(b, a);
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
                   M(a, b);
   #if !X
               else
   #endif
                   M(b, a);
           }
       }
   }
   ```

   After: no code fix is offered. The same holds where the braces did no harm, such as around `M(a,` with a group that chooses one argument.

5. RH5405 — a conditional directive in the header. A build with `X` no longer compiled:

   ```csharp
   // input
   class C
   {
       bool Log(bool a)
       {
           return a;
       }

       void M(bool a, bool b)
       {
           if (a
   #if X
               ) Log(b
   #endif
               );
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       bool Log(bool a)
       {
           return a;
       }

       void M(bool a, bool b)
       {
           if (a
   #if X
               ) Log(b
   #endif
               )
           {
               ;
           }
       }
   }
   ```

   After: no code fix is offered. The same holds where the braces did no harm, such as behind a header whose group only adds an operand.

## Decisions

### The fixes refuse what the formatter refuses

The maintainer decided for the formatter, for every statement that owns a body, `if` and `else` included, that a body whose braces could change or break another build stays unbraced, that it is refused by a cheap check on its cause, also where the braces would do no harm in some of the refused bodies, and that a further shape of this kind needs no question of its own ([What cannot be formatted safely is not formatted](brace-embedded-statements.md#what-cannot-be-formatted-safely-is-not-formatted)). The fixes add the same braces to the same bodies, so they follow that answer with the same conditions.

### All three conditions, not only the directive behind the body

The report named only the `#if` directly behind the body. The other two conditions break another build in the same way, as inputs 4 and 5 show, so leaving them would leave the defect in place for the next shape.

### The conditions stay stated once

SHARED-BRACE-004 names the conditions of FMT-STRUCT-003 instead of defining its own. It is a requirement of its own because its reason, the other builds, differs from that of SHARED-BRACE-003, a body the fix cannot wrap as written.

## Alternatives considered

- **Refuse only the `#if` behind a body that ends in an `if` or a `try`** — rejected: a conditional directive in the header or inside the body still lets the fix break or change another build.
- **Refuse only where the group holds an `else`, `catch`, or `finally`, or where the braces do harm** — rejected: that needs a reading of another build's code (SHARED-FIX-009).
- **Refuse every body with an `#if` directly behind it** — rejected: behind a body that ends in neither an `if` without `else` nor a `try`, no code can continue the body, so the braces are safe.
- **Keep the fix for a group wholly inside an argument list** — rejected: telling it apart from a group that moves the body's end needs more than a cheap check, and formatting leaves that body unbraced as well.
- **Offer the fix with the closing brace behind the group** — rejected: the brace would enclose code the fix cannot judge in another build.
