# A comment line above a type that starts its declaration withholds the RH3103 fix

| | |
|---|---|
| Kind | rare shape |
| Component | RH3103 code fix |

## Input

```csharp
using System;

class C
{
    // note
    Nullable<int> _a;

    // note
    private Nullable<int> _b;

    void M(
        // note
        Nullable<int> c)
    {
    }
}
```

## Output today

RH3103 reports all three. The fix is offered for `_b` only, where `private` stands between the comment and the type; `_a` and `c` get none (`no-fix-offered`). Observed with `scripts/apply-fix.sh RH3103 <fixture-dir>`, under LF and CRLF. RH3103-005 does not name the case. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.

## Question

**1 · RH3103 · Use shorthand for nullable types — a comment line above a type without a modifier**

After, A (recommended): the fix is offered for all three and leaves the comment line as written.

After, B: unchanged.

Why A: the comment does not stand next to the name the fix replaces.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | undocumenting-comment-own-line | #2486 |
