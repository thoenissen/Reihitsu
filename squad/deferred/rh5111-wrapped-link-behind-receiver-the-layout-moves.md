# RH5111 fix misplaces a wrapped link when the layout joins or moves a line in front of the `?`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5111 code fix (RH5111-006), `FormatNodeInDocumentWithContextAsync` (FMT-PIPE-017) |

## Input

```csharp
class A
{
    public A B;
    public int C;

    public static A operator +(A x, A y) => x;

    void M(A a)
    {
        (a +
         a)?.B
            .C =
                5;
    }
}
```

The same with a receiver that is a one-line `switch` expression, with a `/** */` comment inside the receiver, and with a `?` that starts a line in a column the layout changes (`a`, below it `?.B` indented by one level, below it `.C =`).

## Output today

```csharp
        (a +
         a)?.B
            .C = 5;
```

`.C` stands one column to the right of the `?`; in the last shape it stands three columns to its left. The fix takes the column of the `?` from a layout in which the code in front of the assignment is formatted too, while that code stays as written. Produced with `scripts/apply-fix.sh RH5111`, LF and CRLF alike. For a tab in front of the assignment the fix is withheld (SHARED-FIX-015). A receiver that holds a raw string literal on several lines (`a["""…"""]?.B`, with `.C =` below it) gives the same shift, with the literal indented by spaces or by tabs.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | comment-touches-code | #2451 |
| 2026-12-24 | issue #2291 | #2454 |
