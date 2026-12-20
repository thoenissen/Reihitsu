# RH5412–RH5416, RH5418: the empty-type fix respaces the declaration's header

| | |
|---|---|
| Kind | rare shape |
| Component | empty-type code fixes RH5412–RH5416 and RH5418 (SHARED-EMPTY-003) |

## Input

```csharp
public  sealed  class  A
{
}
```

## Output today

```csharp
public sealed class A;
```

Observed with `scripts/apply-fix.sh RH5412 <fixture-dir>` on the branch of PR #2316 at `4703daf` (the same as `main` at `035a71b`), under LF and CRLF. RH6001 does not report the double spaces. SHARED-EMPTY-003 states only the brace replacement; its SHARED-EMPTY-006 example already pins an attribute list moving to its own line.

## Question

**RH5412 · empty type declaration — spacing between the modifiers of the header**

Input: the block above.

Before (`main`):
```csharp
public sealed class A;
```

After, A:
```csharp
public  sealed  class  A;
```

After, B (recommended): as `main`.

Why B: the diagnostic is on the declaration, and A would split one declaration's layout between two owners.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | fix-scope-p9 (issue #1140) | #2316 |
