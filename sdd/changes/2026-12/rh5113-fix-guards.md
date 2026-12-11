# The RH5113 fix is offered for refused declarations and in files with a syntax error

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5113-004, RH5113-005, RH5113-006 |
| Depends on | [fix-layout-scope.md](../2026-11/fix-layout-scope.md) |

## What

The RH5113 fix removes the whitespace and line breaks in front of a declaration's semicolon and lays out nothing through the formatter (RH5113-003). Up to now it was still withheld where the formatter declines to lay the declaration out: in a document whose syntax tree holds an error, and for a declaration that holds a shape the formatter refuses as unsupported (RH5113-004, kept as a decision by [fix-layout-scope.md](../2026-11/fix-layout-scope.md), *RH5113 keeps its withholding*).

After this change:

- The fix is offered whatever the declaration holds in front of the gap, also a shape the formatter refuses (RH5113-005).
- The fix is offered in a document with a syntax error, wherever the error is, when the gap in front of the semicolon holds nothing but whitespace and line breaks. Where the parser left a token it skipped in that gap, the fix stays withheld (RH5113-006).

RH5113-004 is retired. What RH5113 reports does not change, and neither does what the fix writes where it was already offered. No formatter output changes, so no other code fix's result changes.

## Why

The two withholdings came from the time the fix laid the declaration out through the formatter; SHARED-FIX-010 and SHARED-FIX-011 withhold a fix whose formatting the formatter declines, and they no longer cover a fix that formats nothing. Removing whitespace and line breaks in front of `;` changes no token: the `;` cannot merge with the token in front of it, and the code of the declaration is not touched. So a refused shape inside the declaration, or a syntax error elsewhere in the file, makes no difference to the edit, and a reported diagnostic the user can clear in one step showed without a fix.

The syntax-error withholding did protect one input, and it is the reason the second change keeps a guard. In a document with a syntax error, the parser keeps a token it cannot place as skipped-token trivia, and that trivia can stand between the declaration's last token and its `;`: in `int _a` + line break + `) ;`, the `)` is trivia in the gap, the diagnostic is reported, and removing the gap would delete the `)` — code the author wrote (SHARED-FIX-003). Measured on `main` (962b685) with the RH5113 analyzer and the fix's text edit applied by hand, under LF and CRLF. The guard is a cheap check of the gap's trivia (`sdd/policy.md`, *Code-fix coverage*).

## Visible output changes

Every case below is reported today with no fix. After the change, the fix is offered and gives the shown result, unless stated otherwise. Fix All follows the single fixes: in a document with a syntax error it now fixes each reported semicolon whose gap holds only whitespace and line breaks, where today it leaves the document unchanged.

### 1 · A declaration that holds a shape the formatter refuses

A comment inside a field's variable declaration (FMT-UNSUP-004):

```csharp
class C
{
    int /* c */ _a
        ;
}
```

Before: no fix offered. After:

```csharp
class C
{
    int /* c */ _a;
}
```

A directive between the declarators of a field (FMT-UNSUP-010):

```csharp
class C
{
    private int _a,
#pragma warning disable CS0169
        _b
        ;
#pragma warning restore CS0169
}
```

Before: no fix offered. After:

```csharp
class C
{
    private int _a,
#pragma warning disable CS0169
        _b;
#pragma warning restore CS0169
}
```

A comment behind the `=` of a property's initializer (FMT-UNSUP-020):

```csharp
class C
{
    int P { get; } = /* five */ 5
        ;
}
```

Before: no fix offered. After:

```csharp
class C
{
    int P { get; } = /* five */ 5;
}
```

A comment or directive in the gap in front of the `;` is not this case: such a semicolon is not reported at all (SHARED-JOIN-001), before and after.

### 2 · A file with a syntax error

A syntax error elsewhere in the file (the parameter list of `M` is not closed):

```csharp
class C
{
    private int _a
        ;

    void M(
}
```

Before: no fix offered. After:

```csharp
class C
{
    private int _a;

    void M(
}
```

A syntax error inside the declaration itself (the initializer has no value); the gap holds only whitespace and a line break:

```csharp
class C
{
    int _a =
        ;
}
```

Before: no fix offered. After:

```csharp
class C
{
    int _a =;
}
```

The other side of the boundary — a token the parser skipped stands in the gap:

```csharp
class C
{
    int _a
        ) ;
}
```

Before: reported, no fix offered. After: unchanged — reported, no fix offered, because removing the gap would delete the `)`.

## Decisions

_Pending the maintainer's answers to the two visible output changes above._

### RH5113-004 is retired, not rewritten

The decision it recorded is reversed, so it keeps its heading with `Status: Retired`, and the two decisions that replace it — one per withholding, with different reasons — are RH5113-005 and RH5113-006.

### The boundary in a file with a syntax error is the gap's trivia

The fix's edit removes the text between the declaration's last token and its `;`. What decides whether that is safe is what that text holds, not where the syntax error is, so the condition is stated on the gap: nothing but whitespace and line breaks. In a document without a syntax error the condition holds for every reported semicolon, because a comment, a directive, or disabled text in the gap keeps the semicolon from being reported (SHARED-JOIN-001) and skipped tokens occur only where the parser met an error.

## Alternatives considered

- **Deleting both withholdings without a guard**, as thoenissen/Reihitsu#1777 proposed — rejected: in a document with a syntax error the fix would delete a token the parser skipped in the gap.
- **Keeping the withholding in every file with a syntax error and offering the fix only for refused shapes** — the maintainer's option B of the second output question; it withholds the fix for every reported semicolon of a broken file to protect the one gap shape that holds a skipped token.
- **Offering the fix in a file with a syntax error only where the declaration itself holds no error** — not proposed: the edit removes only whitespace and line breaks, so an error inside the declaration makes no difference to it, and the check would be a second boundary with no input it protects.
