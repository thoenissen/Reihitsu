# The RH5113 fix is offered for refused declarations and in files with a syntax error

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5113-004, RH5113-005, RH5113-006 |
| Depends on | [fix-layout-scope.md](../2026-11/fix-layout-scope.md) |

## What

The RH5113 fix removes the whitespace and line breaks in front of a declaration's semicolon and lays out nothing through the formatter (RH5113-003). Up to now it was still withheld where the formatter declines to lay the declaration out: in a document whose syntax tree holds an error, and for a declaration that holds a shape the formatter refuses as unsupported (RH5113-004, kept as a decision by [fix-layout-scope.md](../2026-11/fix-layout-scope.md), *RH5113 keeps its withholding*).

After this change:

- The fix is offered whatever the declaration holds in front of the gap, also a shape the formatter refuses (RH5113-005).
- The fix is offered in a document with a syntax error when the error is outside the declaration that owns the semicolon. Where the declaration itself holds a syntax error, between its first token and its semicolon, the fix stays withheld (RH5113-006).

RH5113-004 is retired. What RH5113 reports does not change, and neither does what the fix writes where it was already offered. No formatter output changes, so no other code fix's result changes.

## Why

The two withholdings came from the time the fix laid the declaration out through the formatter; SHARED-FIX-010 and SHARED-FIX-011 withhold a fix whose formatting the formatter declines, and they no longer cover a fix that formats nothing.

The refused-shape withholding protects no input. In a document without a syntax error, the gap of a reported semicolon holds only whitespace and line breaks (SHARED-JOIN-001), so the edit cannot reach a comment or directive the formatter refuses. Measured with the fix's rewrite on every refused shape the change lists, and on `int /** c */ _a`, `private /* c */ int _a` behind `int _x;` on its line, a field whose lambda body holds `#region`, and `event Action /* c */ E`: under LF and CRLF only the gap in front of `;` changed, and no output held a syntax error.

The syntax-error withholding does protect inputs, all of them with the error inside the declaration. The parser's error recovery can end the token in front of the gap at the line break — an unterminated string, character, interpolated, or raw string literal — so that removing the gap moves the `;` into the literal: `string _a = "abc` + line break + `;` becomes `string _a = "abc;`, which changes the literal and loses the declaration's `;`. Or it keeps code in the gap — a token it skipped (`int _a` + line break + `) ;`), a token skipped as trivia of a token it inserted as missing (`int _a = M(1` + line break + `] ;`), or a merge-conflict marker — so that removing the gap deletes it. Each breaks SHARED-FIX-003. Measured on `main` with the RH5113 analyzer and the fix's rewrite, under LF and CRLF. Each of these inputs holds a syntax error between the declaration's first token and its `;`, and an error elsewhere in the file changes nothing about the edit, so the withholding is narrowed to the declaration, a cheap check of the declaration's tokens and trivia (`sdd/policy.md`, *Code-fix coverage*).

## Visible output changes

Every case below is reported today with no fix. After the change, the fix is offered and gives the shown result, unless stated otherwise. Fix All follows the single fixes: in a document with a syntax error it now fixes each reported semicolon whose declaration holds no syntax error, where today it leaves the document unchanged.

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

A merge-conflict marker in front of the declaration's first token:

```csharp
class C
{
<<<<<<< HEAD
    int _a
        ;
=======
    int _b;
>>>>>>> other
}
```

Before: no fix offered. After:

```csharp
class C
{
<<<<<<< HEAD
    int _a;
=======
    int _b;
>>>>>>> other
}
```

The other side of the boundary — the declaration itself holds the syntax error. Each of the following is reported and gets no fix, before and after; the line behind each shows what the edit would write if it were offered:

```csharp
class C
{
    string _a = "abc
        ;
}
```

Joining would write `string _a = "abc;`: the `;` moves into the unterminated string. The same holds for `'a`, `$"abc`, and `"""abc` in front of the gap.

```csharp
class C
{
    int _a = M(1
        ] ;
}
```

Joining would write `int _a = M(1;`: the `]`, which the parser keeps as trivia of the missing `)`, is deleted.

```csharp
class C
{
    int _a
        ) ;
}
```

Joining would write `int _a;`: the skipped `)` is deleted. The same holds for a merge-conflict marker line in the gap.

```csharp
class C
{
    int _a =
        ;
}
```

Joining would write `int _a =;`, which deletes no code; the fix is withheld because the declaration holds the error, the price of a boundary stated by the error rather than by what the gap holds.

## Decisions

### The fix is offered for a declaration that holds a refused shape

The maintainer's answer to the first visible output change (§1): the fix is offered for a reported semicolon whatever the declaration holds in front of the gap, also a comment or directive the formatter refuses, and it joins only the `;`, leaving that code as written (RH5113-005). Keeping the withholding, the other answer, was rejected.

### The fix is offered in a file with a syntax error unless the declaration holds it

The maintainer's answer to the second visible output change (§2): in a file with a syntax error, the fix is offered unless the declaration that owns the semicolon holds the error itself, from its first token through its `;`; the four boundary inputs shown above stay without a fix, and a conflict marker above the declaration does not withhold it (RH5113-006). Keeping the withholding in every file with a syntax error, the other answer, was rejected.


### RH5113-004 is retired, not rewritten

The decision it recorded is reversed, so it keeps its heading with `Status: Retired`, and the two decisions that replace it — one per withholding, with different reasons — are RH5113-005 and RH5113-006.

### The boundary in a file with a syntax error is the declaration

The fix is withheld where the declaration that owns the semicolon holds a syntax error from its first token through its `;`, both included, and offered otherwise. The trivia in front of the first token and behind the `;` is left out, because the edit never reaches it; this keeps the fix on offer below a conflict marker or a malformed documentation comment. Only a diagnostic of severity error counts, so a parser warning — CS1570 in a documentation comment in `Diagnose` mode — never withholds the fix in a file without an error, where it is offered today. The condition is stated by its cause, the syntax error, and not by what the gap holds: a list of trivia kinds in the gap missed the unterminated literals, whose gap holds only whitespace, and the token skipped as trivia of a missing token, which sits between the two tokens such a check looks at. The attribute-target split fix draws the same boundary (SHARED-ATTR-025), and both are one decision about a fix that edits text in a file with a syntax error.

## Alternatives considered

- **Deleting both withholdings without a guard**, as thoenissen/Reihitsu#1777 proposed — rejected: in a document with a syntax error the fix would move the `;` into an unterminated literal or delete code the parser kept in the gap (SHARED-FIX-003).
- **Offering the fix in a file with a syntax error where the gap holds only whitespace and line breaks** — rejected: the gap of an unterminated literal holds only whitespace, and a token skipped as trivia of a missing token is not trivia of either token around the gap, so the fix would still corrupt code.
- **Keeping the withholding for a declaration that holds a refused shape** — rejected by the maintainer (option B of the first output question): the fix never touches the refused code, so the withholding protects no input and leaves a diagnostic the user can only clear by hand.
- **Keeping the withholding in every file with a syntax error and offering the fix only for refused shapes** — rejected by the maintainer (option B of the second output question): it withholds the fix for every reported semicolon of a broken file, also where the error is far from the declaration.
- **Checking the whole declaration with its leading and trailing trivia** — rejected: it withholds the fix below a conflict marker the edit never reaches, and, counting warnings, for a malformed documentation comment in a file without an error, where the fix is offered today.
- **Counting every diagnostic of the declaration, warnings included** — rejected: a warning marks no broken code, and the fix is offered today in a file without an error whatever warnings the parser reports.
