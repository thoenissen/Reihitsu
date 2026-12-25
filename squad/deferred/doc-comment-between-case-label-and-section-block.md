# A `/** */` comment between a case label and the block that forms the section's body

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase; FMT-BREAK-008, FMT-BREAK-035 |

## Input

```csharp
class C
{
    void A()
    {
    }

    void M(int x)
    {
        switch (x) { case 1: /** a */ { A(); } break; }
    }
}
```

## Output today

`scripts/format.sh <file>` leaves the comment on the label's line, and a second run is stable:

```csharp
        switch (x)
        {
            case 1: /** a */
                {
                    A();
                }
                break;
        }
```

In front of any other first statement, such as `case 1: /** a */ A();`, the comment stays on the label's line too, because it documents nothing (FMT-DOC-014). No code is damaged. No file of `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Question

Settled: the maintainer chose A, and FMT-BREAK-103 states it. The comment stays on the label's line and the `{` starts its own line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | switch-doc-mode | #2435 |
| 2026-12-24 | doc-comments-behind-code | #2452 |
| 2026-12-25 | section-block-comment | #2491 |
