# Formatter: quadratic time on a constraint clause whose commas all start a line

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase, the constraint clause (FMT-BREAK-037); the RH5130 fix reaches it |

## Input

A generated file with one clause of plain names in which every comma starts a line:

```csharp
class C<T>
    where T : I0
              , I1
              , I2
{
}
```

## Output today

The clause is laid out with the commas at the end of the lines. Wall time of `reihitsu-format --check`, next to lists of the same shape:

| Constraints | Constraint clause | Argument list | Parameter list |
|---|---|---|---|
| 400 | 0.6 s | 0.6 s | 0.6 s |
| 3200 | 2.5 s | 1.1 s | 1.1 s |
| 6400 | 8.4 s | 1.5 s | 1.7 s |
| 12800 | 32.5 s | 3.0 s | 3.5 s |

With the commas at the end of the lines, the time grows about linearly. The cost test of the RH5130 fix uses a long clause with a single comma at the start of a line, so it does not guard this shape. It damages no user code. No file of `src/` or `thoenissen/Scruffy` holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | constraints-one-per-line | #2592 |
