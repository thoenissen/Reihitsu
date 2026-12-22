# The gap in front of a positional pattern's parenthesis is kept as written

| | |
|---|---|
| Kind | rare shape |
| Component | formatter horizontal spacing (FMT-SPACE-002, FMT-SPACE-034) |

## Input

```csharp
class C
{
    bool M(object o)
    {
        return o is System.ValueTuple<int, int> (1, 2);
    }
}
```

No requirement decides the gap between a positional pattern's type and its `(`; an object creation's and an invocation's argument list are tight (FMT-SPACE-034). No damage; no corpus hit in `src/` (`thoenissen/Scruffy` not checked).

## Output today

Unchanged (`scripts/format.sh` on a fixture outside the repository):

```csharp
class C
{
    bool M(object o)
    {
        return o is System.ValueTuple<int, int> (1, 2);
    }
}
```

## Question

**Formatter · the space in front of a positional pattern's parenthesis**

Before: unchanged; `ValueTuple<int, int>(1, 2)` written tight is kept too.

After, A (recommended): `o is System.ValueTuple<int, int>(1, 2)`.

After, B: unchanged.

Why A: a positional pattern's parenthesis belongs to the type in front of it as an object creation's argument list does.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | spacing-pairs | #2307 |
| 2026-12-22 | declaration-spread-spacing | #2425 |
