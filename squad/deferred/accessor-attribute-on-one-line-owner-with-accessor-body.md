# RH5530 and RH5531 on a one-line property whose accessor has a body, and on a one-line event, were not specified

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

The rule specs now state the result: RH5530-001, RH5531-001, and SHARED-ATTR-006, by an answer of the maintainer. No damage; no corpus hit in `src/` or `thoenissen/Scruffy`.

## Output today

RH5530 reports every attribute list on the four members, as RH5527 does for `return:` lists, and RH5531 reports none of them (`scripts/apply-fix.sh --diagnostics-only RH5530` and `RH5531` on a fixture outside the repository, LF and CRLF alike). The question of this entry is answered; it waits for the maintainer to drop it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | rule-page-exceptions | #2428 |
| 2026-12-24 | issue #1445 | #2479 |
