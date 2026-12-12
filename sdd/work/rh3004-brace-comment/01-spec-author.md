Role: spec author
Commit: 25055f3
Verdict: shape question

The issue's own question decides the shape of the whole draft: under A, RH3004-003 changes into a principle — the trivia behind the block's closing brace is the trivia behind the anonymous method in every position — and the run writes a change doc; under B, nothing visible changes, RH3004-003 gains a clarification that the trivia behind the brace is part of the block wherever RH3004-012 adds no parentheses, and no change doc is needed. So only the question is handed over here; the full draft follows the answer.

## Changed requirements

_None yet._ On answer A: RH3004-003 — changed (first item: the trivia behind the closing brace is never part of the block, in every position), RH3004-012 — clarified (its trivia sentence then restates RH3004-003 instead of being the only position it holds for), and a change doc under `sdd/changes/2026-12/`. On answer B: RH3004-003 — clarified, no change doc.

## Examples for the tests

_None yet._ The fixtures under *Examples checked* are the seed: one test per position (argument, assignment value, variable initializer, conditional branch, parenthesized expression, return statement, `//` comment), plus the boundary (comment in front of `}`).

## Examples checked

- Today's output on `25055f3`, `scripts/apply-fix.sh RH3004` on fixtures in `/tmp/rh3004fx`, LF and CRLF alike: argument, assignment value, variable initializer, conditional branch, parenthesized expression, and return statement with `/* x */` behind `}` all keep the block body, with the comment behind the `}`; a `//` comment behind `}` in an argument keeps the block body; a comment in front of `}` keeps the block body; the cast operand `(Func<int>)delegate () { return 1; } /* c */ + h` gives `(Func<int>)(() => 1) /* c */ + h`. All 10 arms `fixed`; `scripts/compile-fixture.sh /tmp/rh3004fx`: 5 of 5 compile.
- Option A's outputs, written by hand in `/tmp/rh3004after`: `scripts/compile-fixture.sh` 3 of 3 compile. `scripts/format.sh` run twice on a copy leaves the argument, assignment, initializer, conditional, parenthesized, and return outputs unchanged. For the `//` case the formatter moves the `)` on the next line to column 10 (under the argument); that `)` is outside the node the fix formats, and today's fix also leaves it in column 8, so option A shows it unchanged.

## Output questions

**1 · RH3004 · Use lambda syntax — a comment behind the closing brace of an anonymous method that only returns a value**

The choice applies to every position where the fix adds no parentheses. That covers an argument, an assignment's value (compound assignments included), a variable initializer, a branch of a conditional expression, an expression inside parentheses, a return value, and any other position that is not an operand of a cast, a binary operator, or `!`. The list is complete. In operand positions, the result is already A's (see the last neighbour below).

Input:
```csharp
N(delegate () { return 1; } /* c */);
p = delegate () { return 2; } /* d */;
Func<int> v = delegate () { return 3; } /* e */;
Func<int> w = b ? delegate () { return 4; } /* f */ : null;
Func<int> x = (delegate () { return 5; } /* g */);
return delegate () { return 6; } /* h */;
```

Before (`main`):
```csharp
N(() =>
  {
      return 1;
  } /* c */);
p = () =>
    {
        return 2;
    } /* d */;
Func<int> v = () =>
              {
                  return 3;
              } /* e */;
Func<int> w = b ? () =>
                  {
                      return 4;
                  } /* f */ : null;
Func<int> x = (() =>
               {
                   return 5;
               } /* g */);
return () =>
       {
           return 6;
       } /* h */;
```

After, A (recommended): the comment stands behind the lambda, and the body becomes an expression body.
```csharp
N(() => 1 /* c */);
p = () => 2 /* d */;
Func<int> v = () => 3 /* e */;
Func<int> w = b ? () => 4 /* f */ : null;
Func<int> x = (() => 5 /* g */);
return () => 6 /* h */;
```

After, B: as Before. A comment behind the closing brace keeps the block body in these positions.

Neighbours on each side of the boundary, with their output under each option:

- A `//` comment behind the closing brace, input:
  ```csharp
  N(delegate () { return 1; } // c
  );
  ```
  A:
  ```csharp
  N(() => 1 // c
  );
  ```
  B, and today:
  ```csharp
  N(() =>
    {
        return 1;
    } // c
  );
  ```
- A comment *in front of* the closing brace keeps the block body under both options, as today:
  ```csharp
  N(delegate () { return 1; /* c */ });
  ```
  ```csharp
  N(() =>
    {
        return 1; /* c */
    });
  ```
- An operand of a cast or a binary operator gives the same result under both options, as today: `(Func<int>)delegate () { return 1; } /* c */ + h` becomes `(Func<int>)(() => 1) /* c */ + h`.

Why A: the comment sits outside the anonymous method's braces, as it does in operand positions. Under A it gets the same result in every position. Under B, the result depends on where the anonymous method stands.

## Internal choices

- Not a question for the maintainer: under A, the trivia behind the closing brace is still the same trivia, and only its owner changes. It is written behind the lambda's expression body, on the same line, where the brace stood. The block is decided by what stands between its braces, so the leading trivia of `}` stays part of the block. The alternative is a per-position list of where the brace's trivia counts, and I recommend against it.

## Follow-up candidates

_None._
