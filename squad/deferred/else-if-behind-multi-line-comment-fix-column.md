# The RH5403 fix puts an `else if`'s braces under the `if` when a comment spanning lines stands between `else` and `if`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5403 code fix, node-level formatting of an `else if` target (FMT-PIPE-036) |

## Input

```csharp
class C
{
    void M(bool a, bool b, int c)
    {
        if (a)
        {
        }
        else /* a
           b */ if (b) { c++; }
    }
}
```

## Output today

```csharp
        else /* a
           b */ if (b)
                {
                    c++;
                }
```

Produced with `scripts/apply-fix.sh RH5403` (LF and CRLF). `scripts/format.sh` on that output moves the braces to column 8, so the fix's result is not stable under formatting (SHARED-FIX-007). No code is damaged; no corpus hit. The neighbouring label shape (a comment directly in front of a label's statement) withholds the fix instead.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | embedded-statement-lines | #2383 |
