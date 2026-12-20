# An extension block whose type parameter list stands on the line after `extension` keeps the line break

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line breaks, the head joins (FMT-BREAK-057, FMT-BREAK-066) |

## Input

```csharp
static class X
{
    extension
        <TA>(TA a)
    {
    }
}
```

`extension⏎(int i)` is already joined; only the type parameter list in front of the parameter list keeps its break. No damage; no corpus hit (`src/` and `thoenissen/Scruffy`).

## Output today

Unchanged (`scripts/format.sh` on a fixture outside the repository):

```csharp
static class X
{
    extension
        <TA>(TA a)
    {
    }
}
```

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-17 | declaration-head-joins | #2319 |
