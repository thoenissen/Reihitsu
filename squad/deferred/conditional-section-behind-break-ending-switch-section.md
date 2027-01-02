# A conditional group in front of a switch section behind a section that ends in `break` gets no blank lines

| | |
|---|---|
| Kind | rare shape |
| Component | the formatter's blank-line phase (FMT-BLANK-006 for statements behind `break`; FMT-BLANK-025/026 for sections behind `}`); RH5011's exemption (RH5011-002) |

## Input

```csharp
class C
{
    void M(int a)
    {
        switch (a)
        {
            case 1:
                a++;
                break;
#if NEVER
            case 3:
                break;
#endif
            case 4:
                a++;
                break;
        }
    }
}
```

## Output today

`scripts/format.sh` leaves the code unchanged: no blank line in front of `#if NEVER` and none behind `#endif`. The same switch with braced sections (`case 1: { a++; break; }`) gets a blank line in front of `#if` and one behind `#endif` (FMT-BLANK-026).

## Question

**1 · Formatter · a conditional group in front of a switch section behind a section that ends in `break`**

Input: as above.

Before (`main`): unchanged.

After, A (recommended): a section behind a `break` is placed like a section behind `}` — a blank line in front of `#if NEVER` and one behind `#endif`.

```csharp
            case 1:
                a++;
                break;

#if NEVER
            case 3:
                break;
#endif

            case 4:
                a++;
                break;
```

After, B: unchanged.

Why A: both kinds of section end then lay out the same way around a conditional section. A also needs a look at RH5011's exemption (RH5011-002).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | blank-lines-members-types | #2309 |
