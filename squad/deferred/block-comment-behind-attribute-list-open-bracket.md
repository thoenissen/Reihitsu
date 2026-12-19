# The space between a block comment behind an attribute list's `[` and the first attribute is removed

| | |
|---|---|
| Kind | rare shape |
| Component | formatter horizontal spacing phase, the gap behind `[` of an attribute list |

## Input

```csharp
class C
{
    [/* c */ A, B]
    void M()
    {
    }
}
```

## Output today

```csharp
class C
{
    [/* c */A, B]
    void M()
    {
    }
}
```

The output is stable on a second pass. Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`, and again on the formatted file.

## Question

**1 · Formatter · a block comment behind an attribute list's `[`**

Input: as above.

Before (`main`): `[/* c */A, B]`.

After, A (recommended): `[/* c */ A, B]`; one space stays between the comment and the attribute.

After, B: unchanged from *Before*.

Why A: a comment the formatter keeps should not lose its separation from the code next to it, as elsewhere on a line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-08 | issue #2173 | #2168 |
| 2026-12-19 | issue #2063 | #2337 |
