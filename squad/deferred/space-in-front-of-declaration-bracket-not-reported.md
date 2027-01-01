# Whitespace in front of a declaration's or a type's opening bracket is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | RH6006, RH6007 |

## Input

```csharp
class C
{
    void N ()
    {
        int [] a = [];
    }
}
```

The formatter removes both gaps (FMT-SPACE-043). RH6006 and RH6007 check the whitespace behind an opening bracket and name the whitespace in front of it as a non-goal. No damage; no corpus hit in `src/`.

## Output today

`scripts/apply-fix.sh RH6006 <fixture-dir>` and `scripts/apply-fix.sh RH6007 <fixture-dir>` on a fixture outside the repository: both are reported, and the fixes write `void N()` and `int[] a`. The maintainer answered the question below with B, so nothing is left open.

## Question

**RH6006, RH6007 · whitespace in front of an opening bracket**

Before: `void N ()` and `int [] a` are not reported.

After, A (recommended): not reported; the formatter corrects the gap without a diagnostic.

After, B: the space in front of the `(` and the `[` is reported.

Why A: the formatter may do more than the analyzers, and both rules are about the whitespace behind the bracket.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | declaration-spread-spacing | #2425 |
| 2027-01-01 | spacing-token-pairs, which reports both | #2570 |
