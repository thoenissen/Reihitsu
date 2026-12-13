# A block comment between a case label and the first statement on its line, when the section gets braces

| | |
|---|---|
| Kind | rare shape |
| Component | formatter `SwitchCaseBracePhase` (`SwitchCaseBraceRewriter`), FMT-SWITCH-007, FMT-PIPE-013 |

## Input

```csharp
switch (x)
{
    case 1: /* c */ A();
        B();
        break;
    case 2:
        C();
        break;
}
```

## Output today

The comment stays behind the label; `A();` moves into the block:

```csharp
switch (x)
{
    case 1: /* c */
        {
            A();
            B();
        }
        break;

    case 2:
        {
            C();
        }
        break;
}
```

Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs` (the input inside a method body).

## Question

**Formatter · switch section braces - a block comment between the label and the first statement**

Input: as above.

Before (`main`): as under *Output today*.

After, A (recommended): unchanged from *Before*; the comment trails the label.

After, B: the comment moves with the statement it stood in front of.

```csharp
switch (x)
{
    case 1:
        {
            /* c */ A();
            B();
        }
        break;

    case 2:
        {
            C();
        }
        break;
}
```

Why A: it is the syntax tree's attachment and the explicit first sentence of the switch-brace layout, and B needs a rule that tells a comment behind a label from one in front of a statement on the same line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-01 | issue #1540 | #1535 |
