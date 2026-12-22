# A blank line between an opening bracket and a property pattern is removed, though FMT-BLANK-019 says it is kept

| | |
|---|---|
| Kind | rare shape |
| Component | Formatter blank-line phase; FMT-BLANK-008, FMT-BLANK-019 |

## Input

```csharp
class C
{
    bool M(string[] a)
    {
        return a is [

            { Length: 0 },
            _
        ];
    }
}
```

## Output today

```csharp
class C
{
    bool M(string[] a)
    {
        return a is [
                        { Length: 0 },
                        _
                    ];
    }
}
```

Observed on `main` at `68909056` with `scripts/format.sh F.cs`. With `"x"` instead of `{ Length: 0 }`, the blank line is kept.

FMT-BLANK-019 says a blank line behind the opening token is kept unless it is also directly before the closing one; FMT-BLANK-008 removes the blank lines directly before an opening brace. The code follows FMT-BLANK-008, and `BlankLineBehindOpeningParenthesisIsRemovedDirectlyBeforePropertyPatternWithoutComment` pins that for the parenthesis. No user code is damaged. No file of this repository's `src/` holds the shape; `thoenissen/Scruffy` was not checked.

## Question

**1 · Formatter output · blank line between an opening bracket and a property pattern**

Input: as above.

Before (`main`): the blank line is removed, as shown under *Output today*.

After, A (recommended): as today; the text of FMT-BLANK-019 gains the exception for an opening brace.

After, B: the author's blank line is kept:

```csharp
        return a is [

                        { Length: 0 },
                        _
                    ];
```

Why A: no blank line stands in front of an opening brace anywhere else in an expression.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | issue #1819 | #2408 |
