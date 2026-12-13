# RH5517 fix on an attributed enum member that shares a line with the members around it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5517 code fix (SHARED-ATTR-008) |

## Input

```csharp
enum E
{
    A, [X] B, C
}
```

## Output today

The fix breaks only behind the attribute list; `A` and `C` stay on the lines they shared:

```csharp
enum E
{
    A, [X]
    B, C
}
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5517 <fixture-dir>` (`fixed`, 1 iteration, LF and CRLF; the fixture declares `XAttribute`). Whole-document formatting gives `A,` / `[X]` / `B,` / `C`, each on a line of its own.

## Question

**1 · RH5517 · Field attributes must be on their own line — an enum member behind another member**

Input:
```csharp
enum E
{
    A, [X] B, C
}
```

Before (`main`):
```csharp
enum E
{
    A, [X]
    B, C
}
```

After, A (recommended): unchanged from *Before*.

After, B:
```csharp
enum E
{
    A,
    [X]
    B,
    C
}
```

Why A: the fix stays narrow, no rule reports its result, and the formatter lays out the rest of the enum.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2284 | #2281 |
