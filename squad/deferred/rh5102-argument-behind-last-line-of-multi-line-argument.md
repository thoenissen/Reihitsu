# RH5102 does not report an argument behind the last line of a multi-line argument

| | |
|---|---|
| Kind | rare shape |
| Component | RH5102 |

## Input

```csharp
class C
{
    void N()
    {
        M(new[]
          {
              1,
              2
          }, 3);
    }

    void M(params object[] values)
    {
    }
}
```

## Output today

Not reported (`scripts/apply-fix.sh --diagnostics-only RH5102 <fixture-dir>`: `no-diagnostic` under LF and CRLF), as RH5102-001 states: no two arguments start on the same line. `scripts/format.sh` puts `3` on its own line. RH5127 reports the same layout in an attribute, as the maintainer decided for that rule.

No file of `src/` or `thoenissen/Scruffy` holds the shape: no argument follows a line that starts with `}`, `"""`, or `)`.

## Question

**RH5102 · Arguments should either all be on one line or each on its own line — an argument behind the last line of a multi-line argument**

After, A (recommended): the list is reported, and the fix writes
```csharp
M(new[]
  {
      1,
      2
  },
  3);
```

After, B: not reported, as today.

Why A: `3` is neither on one line with the whole list nor on a line of its own, and RH5127 reports it in an attribute.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | attribute-argument-lines | #2587 |
