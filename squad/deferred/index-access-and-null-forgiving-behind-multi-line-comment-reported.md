# RH5115 and RH5116 report a token behind the closing `*/` of a comment that spans lines

| | |
|---|---|
| Kind | rare shape |
| Component | RH5115 and RH5116 analyzers (SHARED-COMMENT-012) |

## Input

```csharp
internal class C
{
    private int M(int[] x, string s)
    {
        var a = x /* o
            ne */ [0];
        var b = s /* o
            ne */ !;

        return a + b.Length;
    }
}
```

No file under `src/` holds the shape; `thoenissen/Scruffy` was not checked. It damages no code.

## Output today

`scripts/apply-fix.sh RH5115` and `scripts/apply-fix.sh RH5116` report `no-fix-offered` under LF and CRLF: the `[` and the `!` are reported, without a fix. `scripts/format.sh` refuses the file (`unsupported syntax: a comment or directive in front of an argument list, an element access, or a null-forgiving operator`).

SHARED-COMMENT-012 says that a comment that spans lines belongs to the line it starts on, so a token behind it does not start a line when code stands in front of the comment. RH5124, RH5125, and RH5305 do not report a token in this place.

## Question

Not reported (recommended, as the requirement and the other rules have it), or reported without a fix, as today.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | issues #1827, #1739 | #2579 |
