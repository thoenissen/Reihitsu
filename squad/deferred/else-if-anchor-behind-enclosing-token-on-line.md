# The RH5403 fix lays out an `else if` from the line start when that line starts with a token of an enclosing construct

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
        switch (c)
        {
            case 1: if (a) { } else if (b) { c++; }
                break;
        }
    }
}
```

The same holds when the line starts with an enclosing `{` (`if (c > 0) { if (a) { } else if (b) { c++; }`) or a lambda's `{` (`Run(() => { if (a) { } else if (b) { c++; }`), where the braces land left of the lambda's brace.

## Output today

```csharp
            case 1: if (a) { } else if (b)
            {
                c++;
            }
                break;
```

Produced with `scripts/apply-fix.sh RH5403` (LF and CRLF). RH5204 reports the braces the fix writes in the `case` and enclosing-`{` shapes. No code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | embedded-statement-lines | #2383 |
