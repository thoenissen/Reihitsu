# An accessor behind a `/* */` comment on its line loses its indentation when it moves (RH7108 fix)

| | |
|---|---|
| Kind | rare shape |
| Component | RH7108 code fix |

## Input

```csharp
using System;

class C
{
    private Action _h;

    public event Action E
    {
        remove
        {
            _h -= value;
        }
        /* c */ add
        {
            _h += value;
        }
    }
}
```

## Output today

```csharp
    public event Action E
    {
/* c */ add
{
    _h += value;
}
        remove
        {
            _h -= value;
        }
    }
```

Observed with `scripts/apply-fix.sh RH7108 <fixture-dir>` (`fixed`, 1 iteration, LF and CRLF). The moved accessor starts in column 1. Text is kept, only the indentation is lost. No corpus hit in `src/`; `thoenissen/Scruffy` was not searched.


## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | undocumenting-comment-own-line | #2486 |
