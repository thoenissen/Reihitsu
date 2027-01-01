# A tight `..` of a spread element or a slice pattern is not reported, and the RH3002 fix can leave one

| | |
|---|---|
| Kind | rare shape |
| Component | RH3002 code fix; no rule names the construct |

## Input

```csharp
class C
{
    int[] M(int[] xs)
    {
        return [..(xs)];
    }
}
```

The formatter writes one space behind the `..` (FMT-SPACE-044). No damage; no corpus hit in `src/`.

## Output today

`scripts/apply-fix.sh RH3002 <fixture-dir>` on a fixture outside the repository keeps the gap as written:

```csharp
class C
{
    int[] M(int[] xs)
    {
        return [..xs];
    }
}
```

No analyzer rule reports the missing space, before or after the fix; `[..xs]` stays until the file is formatted.

The maintainer answered the question below with A, so nothing is left open.

## Question

**Analyzer · a spread or a slice without a space behind the `..`**

Before: `[..xs]` and `[1, ..var rest]` are not reported.

After, A (recommended): not reported; the formatter corrects the gap without a diagnostic.

After, B: a new rule reports the missing space.

Why A: the formatter may do more than the analyzers, and no existing rule is about this construct.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | declaration-spread-spacing | #2425 |
| 2027-01-01 | spacing-token-pairs, which adds a rule for the `..` of a range only | #2570 |
