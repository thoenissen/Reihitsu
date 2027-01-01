# A `#pragma warning restore` in front of a lambda's brace, with text the parser skips in the lambda, costs the RH7004 fix

| | |
|---|---|
| Kind | rare shape |
| Component | RH7004 code fix |

## Input

```csharp
class C
{
    void M(System.IDisposable a)
    {
        System.Action x = () =>
#pragma warning restore RH7004
        {
            using var o = a;
            o.ToString();
#pragma foo
            ,
            o.ToString();
        };
        x();
    }
}
```

## Output today

RH7004 is reported, and no code fix is offered, under LF and CRLF. The fix is offered, and its result compiles, when the `restore` line is missing, and also when `#pragma foo` and the `,` are missing. The `,` stands between two moved statements, not in the declaration. Which condition withholds the fix was not examined.

Produced with `scripts/apply-fix.sh RH7004 <fixture-dir>`. No code is damaged; no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | rh7004-skipped-text-fix | #2580 |
