# A node-level `else if` target is laid out from the start of its line

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-PIPE-036 (added), FMT-PIPE-017 (changed: points to the FMT-PIPE-036 exception), FMT-PIPE-018 (changed: points to the FMT-PIPE-036 exception), FMT-PIPE-023 (example changed), FMT-PIPE-024 (changed: the else-if-line fact), RH5403-003 (examples added; no change of its normative sentence) |

## What

When `FormatNodeInDocumentAsync` formats the `if` statement of an `else` clause whose `else` keyword stands on the line of the `if` keyword — the `if` of an `else if` — the lines the indentation phase places by the depth are laid out from the column at which that line starts instead of the column of the `if` keyword. The braces of the `if`, the statements of its body, and the `else` of its own `else` clause with what that clause holds stand under the `else` when the `else` starts its line, and under the token that starts the line when code stands in front of the `else` — the closing brace of the `if` that owns the `else`, or that whole `if`. That is where whole-document formatting places them. The `if` keyword keeps its column, a line aligned to an anchor still follows the anchor, and a continuation line of the condition is still measured from the line on which the `if` stands.

Every other target keeps today's layout. In particular, an `if` that does not start its line for another reason — behind another statement, as the embedded statement of a loop, or behind a label — keeps its braces under the `if` keyword; so does another statement an `else` holds on its line, such as `else while (y) { … }`, under its own keyword; and so does the `if` of an `else` clause that does not stand on the `else`'s line — on a line of its own below `else // c`, or behind the last line of a multi-line comment that began behind the `else`.

The one caller that reaches the case is the RH5403 code fix, which formats the `if` of an `else if` when it reports that `if`'s block, the block of the `else` behind it, or a block further along the chain.

## Why

The RH5403 fix formats the statement that owns the reported block "as the formatter formats it in place" (RH5403-003). For the `if` of an `else if`, it put the braces and the body under the `if` keyword, five or more columns right of where whole-document formatting puts them: the indentation rule reported the result (RH5204), and the next format of the file moved them again. When the reported block was the trailing `else`'s, or a later link of a chain, the fix even moved an `else if` that was already laid out correctly. The maintainer decided the rule: braces stand under the `if`, and for an `else if` at the start of the `else`'s line; so only the `else if` case was wrong (thoenissen/Reihitsu#1521; answers 1A and 2A, then 1A and 2B of the second batch).

The phases format the target as a detached root (FMT-PIPE-023), so they no longer see the `else` in front of it; the entry point tells them whether the root is the `if` of an `else if` on its `else`'s line, and the column at which that line starts is the line-start column it already gives them (FMT-PIPE-024).

## Visible output changes

Each change is a result of the RH5403 code fix; whole-document formatting is unchanged.

1. The `if` of an `else if`; its braces and its body move under the `else`:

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

3. The reported block is the trailing `else`'s block of an `else if` whose own block is already laid out. The fix formats the `if` of the `else if`, and today moves its correct braces from column 8 to 13; they now stay in column 8:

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
           else if (a > 0)
           {
               a--;
           }
           else { a++; }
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

4. Two one-line `else if`s, each on its own line. Formatting the first lays out the rest of the chain, and today moves the second `else if`, which already starts its line in column 8, to column 13; it now stays in column 8:

   ```csharp
   // input
   class C
   {
       void M(bool x, bool y, bool z)
       {
           if (x)
           {
               M(x, y, z);
           }
           else if (y) { M(y, x, z); }
           else if (z) { M(z, x, y); }
       }
   }
   ```

   ```csharp
   // before
   class C
   {
       void M(bool x, bool y, bool z)
       {
           if (x)
           {
               M(x, y, z);
           }
           else if (y)
                {
                    M(y, x, z);
                }
                else if (z)
                {
                    M(z, x, y);
                }
       }
   }
   ```

   ```csharp
   // after
   class C
   {
       void M(bool x, bool y, bool z)
       {
           if (x)
           {
               M(x, y, z);
           }
           else if (y)
           {
               M(y, x, z);
           }
           else if (z)
           {
               M(z, x, y);
           }
       }
   }
   ```

5. The `else` behind the closing brace of the `if` that owns it; the line starts with that brace in column 8, and the braces move from column 15 to column 8:

   ```csharp
   // input
   class C
   {
       void M(bool x, bool y)
       {
           if (x)
           {
               M(x, y);
           } else if (y) { M(y, x); }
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
           } else if (y)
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
           } else if (y)
           {
               M(y, x);
           }
       }
   }
   ```

6. The `else` behind the whole `if` that owns it, on one line; the line starts with that `if` in column 8, and the braces move from column 24 to column 8, not to the `else` in column 19:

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

7. A comment between `else` and `if`; the braces move under the `else`:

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

8. A wrapped condition; `2))` stays aligned under `1`, and only the braces and the body move:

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

Each of these results is clean for RH5204, which reports the misplaced braces of every *before* result. No rule page changes, and no diagnostic changes.

## Decisions

### Only the `else if` changes (maintainer answer 1A)

Asked which column the RH5403 fix should give the braces of a statement that does not start its line, the maintainer stated a rule instead of picking an option: braces stand under the `if`, and for an `else if` under the `else`. Asked back with concrete outputs, the maintainer confirmed it: the `else if` case changes as listed above, and `a++; if (a > 0) { a--; }`, `while (b) if (a) { … }`, and `L: if (a) { … }` keep today's result, braces under the `if` keyword.

### Whole-document formatting is a change of its own (maintainer answer 2A)

Whole-document formatting puts the braces of `while (b) if (a) { … }` in column 12 and of `L: if (a) { … }` in column 8, not under the `if` keyword. The maintainer wants them under the `if` keyword, as the fix writes them, in a follow-up change rather than in this one.

### An `else` behind other code: the braces go where its line starts (maintainer answer 2B of the second batch)

"Under the `else`" and "as whole-document formatting places them" agree only while the `else` starts its line. For `} else if (y) { M(y, x); }` and for `if (x) { } else if (y) { M(y, x); }` on one line, the maintainer chose the column at which the `else`'s line starts, column 8 in both — where whole-document formatting places them, and clean for RH5204 — over the column of the `else` keyword (10 and 19) and over today's result (changes 5 and 6).

### An `if` on a line of its own below its `else` keeps its layout (maintainer answer 1A of the second batch)

When the `if` of an `else` clause starts a line of its own, as in `else // c` followed by `if (y) { M(y, x); }` on the next line, the maintainer kept today's result: the target starts its line, keeps its column, and its braces stand under its `if` (FMT-PIPE-017).

### An `else if` behind a loop header: no handling of its own (maintainer answer of the third batch)

Asked where the fix puts the braces of the `else if` in `while (b) if (x) { } else if (y) { M(b, y, x); }`, all on the loop header's line, the maintainer answered that the fix must not handle this shape specially: its output is whatever the general mechanism gives. FMT-PIPE-036 states that mechanism, with no condition on what stands in front of the `else`: the line starts with the `while` in column 8, so the braces of the `else if` stand in column 8 and its body in column 12:

```csharp
// input
class C
{
    void M(bool b, bool x, bool y)
    {
        while (b) if (x) { } else if (y) { M(b, y, x); }
    }
}
```

```csharp
// after
class C
{
    void M(bool b, bool x, bool y)
    {
        while (b) if (x) { } else if (y)
        {
            M(b, y, x);
        }
    }
}
```

The maintainer also said that the line breaks in front of `if (x)`, in front of its `{ }`, and in front of `else if` should be reported by the layout rules, so that a Fix All breaks the whole shape; no rule reports them today, and that is a change of its own, not of this one.

### The cases the rule decides beyond the confirmed examples

The confirmed rule gives one output for each further shape listed above: the trailing `else` of an `else if` chain is placed by the depth like the braces and follows them (change 2); the same holds when the trailing `else`'s block is the reported one, or the next `else if` of a chain, so the fix no longer moves a link that is already laid out (changes 3 and 4); a comment between `else` and `if` leaves the `if` on the `else`'s line (change 7); and a line aligned to an anchor on the condition's line keeps its alignment (change 8). Two shapes stay on the other side: `else while (y) { … }`, whose statement is no `if`, keeps its braces under `while`, as answer 1A keeps them under the keyword of every statement but the `if` of an `else if`; and an `if` behind the last line of a multi-line comment that began behind the `else` does not stand on the `else`'s line, so it keeps its braces under its `if` like the `if` below `else // c`.

### The line-start column, and a fact that names the root

The column comes from the line-start column the entry point already gives the phases (FMT-PIPE-024); after answer 2B no column of the `else` keyword is needed. The phases still cannot tell an `else if` root from `a++; if (…)`, since both are a detached `if` statement, so the entry point gives them one more plain value: whether the root is the `if` of an `else` clause on its `else`'s line. Reusing the first-token column with the line-start column's value instead was rejected: it would move a line aligned to an anchor on the condition's line (change 8).

### Only `FormatNodeInDocumentAsync`

No caller passes `FormatNodeInDocumentWithContextAsync` the `if` of an `else if` as target, nor such an `if` or its `else` clause as context (`sdd/policy.md`, *Supported inputs*); FMT-PIPE-036 leaves that entry point undecided for it.

## Alternatives considered

- **The braces under the column the line's own statement level gives, for every statement that does not start its line** (the first question's option A) — rejected by the maintainer: for an `if` behind another statement, a loop header, or a label, the braces belong under the `if`.
- **A line break in front of a statement that does not start its line, as whole-document formatting writes one** (option B) — rejected: the maintainer's rule keeps such a statement on its line, and the fix changes nothing in front of the statement it lays out (SHARED-FIX-006).
- **Today's output as intended for the `else if` too** (option C, and option C of the second batch's second question) — rejected by the maintainer.
- **The braces under the `else` keyword where it stands, also behind other code** (second batch, second question, option A) — rejected by the maintainer: `} else if (y)` would get its braces in column 10 and `if (x) { } else if (y)` in column 19, where whole-document formatting does not put them and RH5204 reports them.
- **The braces under the `else` for an `if` on a line of its own below `else // c`** (second batch, first question, option B) — rejected by the maintainer: that `if` starts its line and is laid out like any statement that does.
- **The braces of an `else if` behind a loop header one level deeper than the line start, under the `if (x)` that whole-document formatting would break onto its own line** (third batch, column 12) — rejected by the maintainer's answer: it needs a fact about the loop header that the general mechanism does not have, and the maintainer asked for no handling of this shape.
- **Writing back what the phases decide in front of the target's first token, as the issue proposed** — rejected: it changes every target that does not start its line, which the maintainer's rule keeps, and the line break it would write in front of a member body's `{` is reached by no caller; the `else if` case needs only the start of its line.
- **Retiring a dedicated `else if` input fact** — not applicable: no such fact exists. A comment behind the condition of an `else if` target is kept today (FMT-PIPE-023), and this change keeps it.
