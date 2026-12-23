# RH5104: a documentation comment behind an opening brace is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | RH5104 |

## Input

```csharp
class C
{
    void M(int a)
    { /** a */
        a++;
    }

    void N(int a)
    { /// a
        a++;
    }

    void O(int a)
    { // a
        a++;
    }
}
```

## Output today

RH5104 reports `// a` in `O`, and neither `/** a */` in `M` nor `/// a` in `N`. Observed with `scripts/apply-fix.sh --diagnostics-only RH5104 <fixture-dir>`, under LF and CRLF.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5022-comment-behind-brace | #2442 |
