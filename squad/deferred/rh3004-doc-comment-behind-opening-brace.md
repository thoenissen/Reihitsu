# RH3004 fix: a delimited documentation comment behind the opening brace is moved to its own line and misaligned

| | |
|---|---|
| Kind | rare shape |
| Component | RH3004 code fix |

## Input

```csharp
using System;

class C
{
    Action<int> _f = delegate(int a)
                     { /** a */

                         a++;
                     };
}
```

## Output today

```csharp
using System;

class C
{
    Action<int> _f = (int a) =>
                     {
                       /** a */

                         a++;
                     };
}
```

Observed with `scripts/apply-fix.sh RH3004 <fixture-dir>` (`fixed`, 1 iteration, LF and CRLF). The comment leaves the brace's line and is not aligned with the code below it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5022-comment-behind-brace | #2442 |
| 2026-12-25 | undocumenting-comment-own-line: same output | #2486 |
