# The RH5403 fix aligns the braces with a `/** */` comment in front of the statement

| | |
|---|---|
| Kind | rare shape |
| Component | RH5403 code fix |

## Input

```csharp
class C
{
    int _x;

    void M(int a)
    {
        a++; /** x */ if (_x > 0) { return; }
    }

    void N(int a)
    {
        a++; /* x */ if (_x > 0) { return; }
    }
}
```

## Output today

```csharp
class C
{
    int _x;

    void M(int a)
    {
        a++; /** x */ if (_x > 0)
             {
                 return;
             }
    }

    void N(int a)
    {
        a++; /* x */ if (_x > 0)
                     {
                         return;
                     }
    }
}
```

Observed with `scripts/apply-fix.sh RH5403 <fixture-dir>` (`fixed`, LF and CRLF). The braces stand under the `/** x */` comment instead of under `if`. No text is lost. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.


## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | undocumenting-comment-own-line | #2486 |
