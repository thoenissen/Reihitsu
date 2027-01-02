# RH5205 does not report a brace behind a multi-line comment's closing `*/` when the brace stands in the anchor's column

| | |
|---|---|
| Kind | rare shape |
| Component | RH5205 analyzer (RH5205-001, SHARED-COMMENT-012) |

## Input

```csharp
using System;

class C
{
    void M()
    {
        Func<int> before = () =>
        /* c
         d */              {
                               return 1;
                           };
        Func<int> tail = () => /* c
         d */            {
                             return 1;
                         };
    }
}
```

## Output today

Neither brace is reported, LF and CRLF (`scripts/apply-fix.sh --diagnostics-only RH5205 <fixture-dir>`). SHARED-COMMENT-012 says a brace behind the closing `*/` of a comment that spans lines does not start its line and is reported whatever column it reaches. RH5205 only compares the column, so the same brace is reported as soon as it stands in another column than the anchor. RH5207 reports the shape for an anonymous method.

Whole-document formatting refuses the file as `unsupported syntax: code behind the closing line of a comment that spans several lines` (`scripts/format.sh --dry-run`). No code is changed by either tool. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-29 | anonymous-method-brace-rule | #2536 |
