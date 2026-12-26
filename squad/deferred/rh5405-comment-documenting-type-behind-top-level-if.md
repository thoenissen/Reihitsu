# RH5405, RH5406, RH5407: a comment behind the body that documents the type below a top-level `if`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5405, RH5406, and RH5407 code fixes |

## Input

```csharp
if (args.Length > 0)
    System.Console.WriteLine(); /// x
class D { }
```

The `///` comment documents `D`, because the compiler attaches it to the next token.

## Output today

`scripts/apply-fix.sh RH5405 <fixture-dir>`, under LF and CRLF:

```csharp
if (args.Length > 0)
{
    System.Console.WriteLine();
}
/// x
class D { }
```

The comment moves to a line of its own below the brace. Its text and the type it documents stay the same. RH5406 and RH5407 do the same, and so does the fix for `/** x */`. No test pins the output. With a statement in place of `class D { }`, the comment documents nothing and stays behind `WriteLine();` inside the block.

## Question

**RH5405 · Braces must not be omitted — a comment behind the body that documents the type below it**

After, A (recommended): unchanged from today.

After, B: no fix offered; the diagnostic stays.

Why A: the comment keeps documenting `D`, and formatting the file puts it on the same line of its own.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | brace-fix-following-comments | #2499 |
