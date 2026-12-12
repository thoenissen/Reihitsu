# RH3004: a comment behind the closing brace stands behind the lambda in every position

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH3004-003, RH3004-012 |
| Depends on | [rh3004-parenthesizes-operands.md](rh3004-parenthesizes-operands.md) |

## What

The trailing trivia of an anonymous method's closing brace, such as a comment behind the brace on its line, is now the trivia behind the anonymous method in every position, not part of the block. A block that holds one `return` statement with an expression and no comment between its braces becomes an expression body, also when a comment stands behind its closing brace. The comment then stands behind the lambda. Before this change, that held only where RH3004-012 writes the lambda in parentheses: an operand of a cast, a binary operator, or `!`. In every other position, such as an argument, an assignment's value, a variable initializer, a branch of a conditional expression, an expression inside parentheses, or a returned value, the comment kept a block body.

A comment in front of the closing brace is still part of the block and keeps a block body.

## Why

The anonymous method's syntax ends with its closing brace, so a comment behind that brace stands behind the anonymous method, as a comment behind any other expression does. With the operand positions already giving `(() => 1) /* c */ + h`, the result depended on where the anonymous method stood. Now it is the same in every position.

## Visible output changes

The RH3004 code fix, in every position where it adds no parentheses:

```csharp
N(delegate () { return 1; } /* c */);
p = delegate () { return 2; } /* d */;
Func<int> v = delegate () { return 3; } /* e */;
Func<int> w = b ? delegate () { return 4; } /* f */ : null;
Func<int> x = (delegate () { return 5; } /* g */);
return delegate () { return 6; } /* h */;
N(delegate () { return 7; } // i
);
```

Before:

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
N(() =>
  {
      return 7;
  } // i
);
```

After:

```csharp
N(() => 1 /* c */);
p = () => 2 /* d */;
Func<int> v = () => 3 /* e */;
Func<int> w = b ? () => 4 /* f */ : null;
Func<int> x = (() => 5 /* g */);
return () => 6 /* h */;
N(() => 7 // i
);
```

The fix is now also offered where only a condition of the block-body path withheld it and the comment behind the closing brace was what chose that path: a tab in front of a line the block body would move (RH3004-006), a comment over several lines in the parameter list, or a block over several lines inside an interpolation hole (RH3004-008, second and third conditions). Each gets the expression body that the same input without the comment already gets, with the comment behind it. For example, with tabs as `→`:

```csharp
        p = delegate ()
→{
→    return 1;
→} /* c */;
```

Before: no fix offered; the diagnostic stays.

After:

```csharp
        p = () => 1 /* c */;
```

Unchanged:
- a comment in front of the closing brace, as in `N(delegate () { return 1; /* c */ });`, keeps the block body;
- a comment behind the closing brace of a block that does more than return a value stays behind the block body's closing brace;
- operand positions give `(() => 1) /* c */ + h`, as before.

No formatter output changes. No other code fix writes this node.

## Decisions

### The comment behind the closing brace is never part of the block

The maintainer chose this over keeping the block body (option A of the question about a comment behind the closing brace). It also covers the maintainer's neighbours. A `//` comment behind the brace gives `N(() => 1 // c` and leaves the next line, `);`, unchanged. A comment in front of the brace keeps the block body, and operand positions are unchanged. The boundary is drawn by the syntax tree: the block is decided by the trivia between its braces, from the opening brace's trailing trivia through the closing brace's leading trivia. The closing brace's trailing trivia is written behind the lambda, behind the expression body, behind the block body's closing brace, or behind the added closing parenthesis.

## Alternatives considered

- **Keep the block body wherever no parentheses are added** — rejected by the maintainer. The result would depend on the position.
- **A list of the positions where the brace's trivia counts as outside the block** — rejected. The cause is the token that owns the trivia, not the parent node, and a list would miss positions.
