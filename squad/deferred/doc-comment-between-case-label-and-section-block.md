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

Observed on `main` at `3073d74`. In front of any other first statement, such as `case 1: /** a */ A();`, the comment moves with the statement (FMT-BREAK-035). FMT-BREAK-035 says that this holds for every kind of statement, then leaves the block's braces to FMT-BREAK-008, which names no comment. No code is damaged. No file of `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Question

**Formatter · line breaks - a `/** */` comment between a label and the block that forms the section's body**

Input: as above.

Before (`main`): as under *Output today*.

After, A (recommended): unchanged from *Before*.

After, B (written from the requirement, not run): the comment moves with the block.

```csharp
        switch (x)
        {
            case 1:
                /** a */ {
                    A();
                }
                break;
        }
```

Why A: the block's braces stand on their own lines, and the comment stays where it does for `switch (v) /** a */ {`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | switch-doc-mode | #2435 |
