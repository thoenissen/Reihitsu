# The RH7501 fix is withheld for a comment in front of the closing brace

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH7501-004 |

## What

The RH7501 code fix moves the `break` that ends a section's block behind the block's closing brace and indents it with the whitespace in front of that brace. RH7501-004 did not say what happens when a comment stands there.

With this change, the fix is offered only when nothing but whitespace stands in front of the closing brace on its line. A comment there withholds it, whatever its form and however many there are, and so does the last line of a comment that begins further up. The diagnostic is still reported.

A comment that ends on a line above the brace's line, and a comment behind the brace, are decided as before.

## Why

The fix copied everything in front of the brace on its line as if it were indentation, a comment included. The result held the comment twice. Where the comment began on an earlier line, the copy held only its end, and the result did not compile, which SHARED-FIX-003 rules out.

The shape is rare: no file of this repository's `src/` or of `thoenissen/Scruffy` holds it. RH5104 reports the comment. When the comment starts below the line on which the `break` statement ends, as in both inputs below, the RH5104 fix puts the brace on a line of its own below the comment, and the comment then no longer withholds the RH7501 fix.

## Visible output changes

Only the RH7501 code fix changes. What RH7501 reports, the formatter's output, the CLI, and the rule page do not change. The outputs are the same under LF and CRLF.

### A comment that begins on an earlier line and ends in front of the brace

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                /* a
 */ }
        }
    }
}
```

Before, the result does not compile:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a
 */ }
 */ break;
        }
    }
}
```

After: no code fix is offered; the diagnostic on the `break` stays.

### A comment on the brace's line

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                /* a */ }
        }
    }
}
```

Before, the comment is written twice:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a */ }
                /* a */ break;
        }
    }
}
```

After: no code fix is offered; the diagnostic on the `break` stays.

The same holds for several comments in front of the brace, such as `/* a */ /* b */ }`, and for a documentation comment, such as `/** a */ }`, in every documentation mode of the parse.

### Unchanged: a comment on a line of its own above the brace

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                /* a */
                }
        }
    }
}
```

The fix is offered, before and after:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a */
                }
                break;
        }
    }
}
```

### Unchanged: a comment behind the brace

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                } // a
        }
    }
}
```

The fix is offered, before and after:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                } // a
                break;
        }
    }
}
```

## Decisions

### The fix is withheld for every comment in front of the closing brace on its line

Maintainer answer (option A of the output question): the fix is withheld for both inputs above, and the diagnostic stays. The question covered every comment in front of the closing brace on the brace's line, one or several, `/* */` or `/** */`, and stated that the fix stays offered for a comment on its own line above the brace and for one behind the brace.

### The text in front of the brace decides

The condition is that the closing brace starts its line, as SHARED-BLANK-008 decides it for every rule and the formatter. It lists no comment kinds or positions, so it covers a comment that begins on an earlier line without a case of its own, and it does not depend on the documentation mode of the parse. It is a cheap check of the text the fix already reads (`sdd/policy.md`, *Special cases do not grow the source*).

## Alternatives considered

- **Offer the fix and indent the `break` like the line on which the comment starts** — rejected by the maintainer's answer: the shape is rare, and the RH5104 fix turns it into the ordinary shape in one step.
- **Offer the fix for a comment on one line, and withhold it for one that begins on an earlier line** — rejected by the same answer.
- **Leave the case to SHARED-FIX-017** — rejected: that requirement withholds a fix that changes the comment's line, and this fix keeps the brace's line, with its whole text, on a line of its own.
