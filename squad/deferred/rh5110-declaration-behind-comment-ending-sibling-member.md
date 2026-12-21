# RH5110: a generic member that starts behind a comment that ends a sibling member on the same line

| | |
|---|---|
| Kind | rare shape |
| Component | RH5110 analyzer (RH5110-006) and its code fix |

## Input

```csharp
class C
{
    int _b; /* e */ void P<U>() where U : struct { }
}
```

## Output today

Not reported, so no fix is offered:

```text
no-diagnostic
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5110 <fixture-dir>` and `scripts/apply-fix.sh RH5110 <fixture-dir>`, under LF and CRLF.

The same line without the comment (`int _b; void P<U>() where U : struct { }`) is reported at (3,25)-(3,30), and its fix gives `P` a line of its own with the clause below it. Formatting the input (`scripts/format.sh --dry-run Input.cs`) gives exactly the output shown under B below; the fix itself cannot be run on the input while the rule does not report it.

## Question

**RH5110 · Generic type constraints should be on their own line with proper indentation — a member that starts behind a comment that ends the member in front of it**

Input:
```csharp
class C
{
    int _b; /* e */ void P<U>() where U : struct { }
}
```

Before (`main`): not reported.

After, A (recommended): unchanged, not reported.

After, B: reported at `where`, and the fix gives:
```csharp
class C
{
    int _b; /* e */
    void P<U>()
        where U : struct
    {
    }
}
```

Why A: the shape is rare, and the exception keeps the rule from reporting a member whose line it does not own.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-09 | issue #2193 | #2182 |
| 2026-12-21 | issue #2098 (`int x; /*→*/ int G<T>(…) where …`, a tab inside the comment) | #2376 |
