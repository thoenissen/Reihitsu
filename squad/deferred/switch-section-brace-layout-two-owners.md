# Braces inserted into a switch section are placed by the switch-case brace phase's own code, not by the line-break phase's brace placement

| | |
|---|---|
| Kind | cleanup |
| Component | formatter switch-case brace phase (`SwitchCaseBraceRewriter.AddBraces`), line-break phase (`BracePlacer`, FMT-BREAK-008), blank-line phase (`BlankLineEditor.EnsureBlankLineBeforeSection`) |

## Input

- `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs`: `AddBraces` writes the line breaks around the braces it inserts (the line break behind the last label, in front of the first statement, behind the last statement, behind the `}` or the trailing `break`), and `IsLastLineEndedByFollowingToken` is the narrow check that keeps it from writing one more line break into the gap behind a braced section when the next token already starts its line.
- The line-break phase's brace placement (`BracePlacer`, FMT-BREAK-008) states the same rule for every other block, and the blank-line phase (`BlankLineEditor.EnsureBlankLineBeforeSection`) and the line break in front of a section also write into the gap behind a braced section.

The phase order is line breaks, switch-case braces, blank lines, so the switch-case brace phase cannot leave the layout to the line-break phase without a change of order or a requirement in FMT-SWITCH that names the layout it owns.

## Output today

The two owners agree today. The three shapes from the issue, each in a method body, LF and CRLF, formatted twice with `scripts/format.sh`, give the same text in both runs and the same text under both line endings:

```csharp
switch (x) { case 1: A(); B(); break; case 2: C2(); break; }
switch (x) { case 1: A(); B(); return 1; case 2: return 2; }
switch (x)
{
    case 1: A(); B(); return 1; case 2: return 2; }
```

The first gives

```csharp
switch (x)
{
    case 1:
        {
            A();
            B();
        }
        break;

    case 2:
        {
            C2();
        }
        break;
}
```

and the second and third give

```csharp
switch (x)
{
    case 1:
        {
            A();
            B();

            return 1;
        }
    case 2:
        {
            return 2;
        }
}
```

with no extra blank line in front of the switch's `}`. Observed on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-10-31 | issue #1518 | #1513 |
| 2026-11-02 | every switch section, label, and first statement starts its own line | #1558 |
| 2026-11-02 | line breaks decided before switch braces and blank lines | #1570 |
