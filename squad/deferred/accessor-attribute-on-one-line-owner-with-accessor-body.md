# RH5530 and RH5531 on a one-line property whose accessor has a body, and on a one-line event, are not specified

| | |
|---|---|
| Kind | rare shape |
| Component | RH5530, RH5531 (RH5530-001, RH5531-002, SHARED-ATTR-006) |

## Input

```csharp
using System;

[AttributeUsage(AttributeTargets.All)]
internal class FirstAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.All)]
internal class SecondAttribute : Attribute
{
}

internal class C
{
    internal int Value { [First] get { return 1; } }

    internal event Action Changed { [First] add { } remove { } }

    internal int Other { [First] [Second] get { return 1; } }

    internal event Action Moved { [First] [Second] add { } remove { } }
}
```

SHARED-ATTR-006 covers only a one-line property or indexer whose accessors have no body, so no requirement states the result here. The behavior matches the rule pages; a clarification with tests would write it down. No damage; no corpus hit in `src/` or `thoenissen/Scruffy`.

## Output today

RH5530 reports nothing. RH5531 reports the second attribute list, `[Second]`, on `Other` and on `Moved` (`scripts/apply-fix.sh --diagnostics-only RH5530` and `RH5531` on a fixture outside the repository, LF and CRLF alike).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | rule-page-exceptions | #2428 |
