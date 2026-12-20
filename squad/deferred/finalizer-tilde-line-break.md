# A finalizer's name on the line after `~` keeps the line break

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line breaks, the head joins (FMT-BREAK-066) |

## Input

```csharp
class C
{
    ~
        C()
    {
    }
}
```

The other gaps of a declaration's head are joined; the gap behind a finalizer's `~` has no owner. Joining it would also raise whether a comment there is refused. No damage; no corpus hit (`src/` and `thoenissen/Scruffy`).

## Output today

Unchanged (`scripts/format.sh` on a fixture outside the repository):

```csharp
class C
{
    ~
        C()
    {
    }
}
```

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-17 | declaration-head-joins | #2319 |
