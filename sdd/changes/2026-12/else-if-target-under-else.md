# A node-level `else if` target is laid out from its `else`

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-PIPE-036 (added), FMT-PIPE-017 (changed: points to the FMT-PIPE-036 exception), FMT-PIPE-023 (example changed), FMT-PIPE-024 (changed: the else-column fact), RH5403-003 (example added; no change of its normative sentence) |

## What

When `FormatNodeInDocumentAsync` formats the `if` statement of an `else` clause whose `else` keyword stands on the line of the `if` keyword — the `if` of an `else if` — the lines the indentation phase places by the depth are laid out from the column of the `else` keyword instead of the column of the `if` keyword. The braces of the `if`, the statements of its body, and the `else` of its own `else` clause with what that clause holds stand under the `else`, as whole-document formatting places them. The `if` keyword keeps its column, a line aligned to an anchor still follows the anchor, and a continuation line of the condition is still measured from the line on which the `if` stands.

Every other target keeps today's layout. In particular, an `if` that does not start its line for another reason — behind another statement, as the embedded statement of a loop, or behind a label — keeps its braces under the `if` keyword, and so does the `if` of an `else` clause that starts a line of its own below the `else`.

The one caller that reaches the case is the RH5403 code fix, which formats the `if` of an `else if` whose block it reports.

## Why

The RH5403 fix formats the statement that owns the reported block "as the formatter formats it in place" (RH5403-003). For the `if` of an `else if`, it put the braces and the body under the `if` keyword today, five columns right of where whole-document formatting puts them, so the next format of the file moved them again. The maintainer decided the rule: braces stand under the `if`, and for an `else if` under the `else`; so only the `else if` case was wrong (thoenissen/Reihitsu#1521, answers 1A and 2A).

The phases format the target as a detached root (FMT-PIPE-023), so they no longer see the `else` in front of it; the entry point gives them its column as a plain value, beside the first-token and line-start columns it already gives (FMT-PIPE-024).

## Visible output changes

Each change is a result of the RH5403 code fix; whole-document formatting is unchanged.

1. The `if` of an `else if`:

   ```csharp
   // input
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           }
           else if (y) { M(y, x); }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           }
           else if (y)
                {
                    M(y, x);
                }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           }
           else if (y)
           {
               M(y, x);
           }
       }
   }
   ```

2. An `else if` with an `else` of its own; the trailing `else` and its block move under the first `else` too:

   ```csharp
   // input
   class C
   {
       void M(bool x, int a)
       {
           if (x)
           {
               a++;
           }
           else if (a > 0) { a--; } else { a++; }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x, int a)
       {
           if (x)
           {
               a++;
           }
           else if (a > 0)
                {
                    a--;
                }
                else
                {
                    a++;
                }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x, int a)
       {
           if (x)
           {
               a++;
           }
           else if (a > 0)
           {
               a--;
           }
           else
           {
               a++;
           }
       }
   }
   ```

3. An `else if` behind code on the `else`'s line; the braces stand under the `else` where it stands, in column 19 instead of 24:

   ```csharp
   // input
   class C
   {
       void M(bool x, bool y)
       {
           if (x) { } else if (y) { M(y, x); }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x, bool y)
       {
           if (x) { } else if (y)
                           {
                               M(y, x);
                           }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x, bool y)
       {
           if (x) { } else if (y)
                      {
                          M(y, x);
                      }
       }
   }
   ```

4. A comment between `else` and `if`; the braces stand under the `else`:

   ```csharp
   // input
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           }
           else /* c */ if (y) { M(y, x); }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           }
           else /* c */ if (y)
                        {
                            M(y, x);
                        }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           }
           else /* c */ if (y)
           {
               M(y, x);
           }
       }
   }
   ```

5. A wrapped condition; `2))` stays aligned under `1`, and only the braces and the body move:

   ```csharp
   // input
   class C
   {
       void M(bool x, int a)
       {
           if (x)
           {
               a++;
           }
           else if (N(1,
                   2)) { a--; }
       }

       bool N(int x, int y)
       {
           return x > y;
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x, int a)
       {
           if (x)
           {
               a++;
           }
           else if (N(1,
                      2))
                {
                    a--;
                }
       }

       bool N(int x, int y)
       {
           return x > y;
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x, int a)
       {
           if (x)
           {
               a++;
           }
           else if (N(1,
                      2))
           {
               a--;
           }
       }

       bool N(int x, int y)
       {
           return x > y;
       }
   }
   ```

No rule page changes, and no diagnostic changes.

## Decisions

### Only the `else if` changes (maintainer answer 1A)

Asked which column the RH5403 fix should give the braces of a statement that does not start its line, the maintainer stated a rule instead of picking an option: braces stand under the `if`, and for an `else if` under the `else`. Asked back with concrete outputs, the maintainer confirmed it: the `else if` case changes as listed above, and `a++; if (a > 0) { a--; }`, `while (b) if (a) { … }`, and `L: if (a) { … }` keep today's result, braces under the `if` keyword.

### Whole-document formatting is a change of its own (maintainer answer 2A)

Whole-document formatting puts the braces of `while (b) if (a) { … }` in column 12 and of `L: if (a) { … }` in column 8, not under the `if` keyword. The maintainer wants them under the `if` keyword, as the fix writes them, in a follow-up change rather than in this one.

### The cases the rule decides beyond the confirmed example

The confirmed rule gives one output for each further shape listed above: the trailing `else` of an `else if` chain is placed by the depth like the braces and follows them under the `else` (change 2); an `else` that stands behind other code keeps its column, and the braces stand under it there (change 3); a comment between `else` and `if` leaves the `if` on the `else`'s line (change 4); and a line aligned to an anchor on the condition's line keeps its alignment (change 5).

### An `if` on a line of its own below its `else` keeps its layout

When the `if` of an `else` clause starts a line of its own, as in `else // c` followed by `if (y) { M(y, x); }` on the next line, the target starts its line, keeps its column, and its braces stand under its `if` as today (FMT-PIPE-017). The `else` is then on another line, and no line of the target shares its column.

### Only `FormatNodeInDocumentAsync`

No caller passes `FormatNodeInDocumentWithContextAsync` the `if` of an `else if` as target, nor such an `if` or its `else` clause as context (`sdd/policy.md`, *Supported inputs*); FMT-PIPE-036 leaves that entry point undecided for it.

## Alternatives considered

- **The braces under the column the line's own statement level gives, for every statement that does not start its line** (the first question's option A) — rejected by the maintainer: for an `if` behind another statement, a loop header, or a label, the braces belong under the `if`.
- **A line break in front of a statement that does not start its line, as whole-document formatting writes one** (option B) — rejected: the maintainer's rule keeps such a statement on its line, and the fix changes nothing in front of the statement it lays out (SHARED-FIX-006).
- **Today's output as intended for the `else if` too** (option C) — rejected by the maintainer.
- **Writing back what the phases decide in front of the target's first token, as the issue proposed** — rejected: it changes every target that does not start its line, which the maintainer's rule keeps, and the line break it would write in front of a member body's `{` is reached by no caller; the `else if` case needs only the column of the `else`.
- **Retiring a dedicated `else if` input fact** — not applicable: no such fact exists. A comment behind the condition of an `else if` target is kept today (FMT-PIPE-023), and this change keeps it.
