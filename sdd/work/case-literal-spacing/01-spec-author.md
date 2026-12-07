Role: spec author
Commit: f245197
Verdict: shape question

No spec diff or change doc is written yet. One output question decides the shape of the requirement, so I stopped before the full draft (`squad/roles/spec-author.md`, *Before the full draft*).

## Premise check

- The issue's premise holds for the three forms it names: with `scripts/format.sh` on `main` (f245197), `case"x":`, `case@"y":`, and `case'c':` come out unchanged.
- The issue's reason for option A is wrong: "the `case` keyword is spaced in front of every other operand". It is not. No rule decides the gap behind `case` except FMT-SPACE-031 (a verbatim identifier, `case@N.K.V`) and FMT-SPACE-009 (a brace, `case{ }` becomes `case { }`). `case(1):`, `case-2:`, `case~7:`, `case[1]:`, `case$"z":`, `case"""r""":`, `goto case"x";`, and `goto case-2;` all stay tight. A relational pattern gets its space only behind the operator, so `case>9:` becomes `case> 9:`.
- `is` really is spaced in front of everything: `o is"z"`, `i is(1)`, `i is-2`, `i is<5`, `a is[1]`, `o is$"q"` all get one space (it is a binary operator, FMT-SPACE-010). `not` is spaced in front of everything (FMT-SPACE-024).
- Reachability: whole-document formatting and the CLI reach the gap whenever the author writes it. No line-break join produces it: `case⏎"x":`, `case⏎(1):`, `case⏎-2:`, and `goto case⏎(1);` keep their line break.
- No prompt text carried an intended fix or a hoped-for verdict.

## Output questions

**1 · Formatter · the gap behind `case` when no space is written**

The issue asks only about a string or character literal behind `case`. The same empty gap exists in front of every other token that can follow `case` without whitespace, and behind the `case` of `goto case`. The answer decides whether the new rule is one case or a principle.

Input:
```csharp
class C
{
    int M(string s, char c, int i, int[] a)
    {
        switch (s)
        {
            case"x":
                return 1;
            case@"y":
                return 2;
            case$"z":
                return 3;
            case"""r""":
                goto case"x";
        }

        switch (c)
        {
            case'c':
                return 4;
        }

        switch (i)
        {
            case(1):
                return 5;
            case-2:
                return 6;
            case>9:
                return 7;
            case~7:
                goto case-2;
        }

        switch (a)
        {
            case[1]:
                return 8;
        }

        return 0;
    }
}
```

Before (`main`): every line unchanged, except `case>9:`, which becomes `case> 9:`.

After, A (recommended): one space behind every `case` keyword, in a `case` label and in `goto case`, whatever token follows. This list is complete: it covers every token that can follow `case`.
```csharp
class C
{
    int M(string s, char c, int i, int[] a)
    {
        switch (s)
        {
            case "x":
                return 1;
            case @"y":
                return 2;
            case $"z":
                return 3;
            case """r""":
                goto case "x";
        }

        switch (c)
        {
            case 'c':
                return 4;
        }

        switch (i)
        {
            case (1):
                return 5;
            case -2:
                return 6;
            case > 9:
                return 7;
            case ~7:
                goto case -2;
        }

        switch (a)
        {
            case [1]:
                return 8;
        }

        return 0;
    }
}
```

After, B: one space behind `case`, in a label and in `goto case`, only in front of a string or character literal of any form: `"x"`, `@"y"`, `'c'`, `$"z"`, `"""r"""`. Everything else stays as it is today: `case(1):`, `case-2:`, `case> 9:`, `case~7:`, `goto case-2;`, `case[1]:`.
```csharp
            case "x":
                return 1;
            case @"y":
                return 2;
            case $"z":
                return 3;
            case """r""":
                goto case "x";
...
            case 'c':
                return 4;
...
            case(1):
                return 5;
            case-2:
                return 6;
            case> 9:
                return 7;
            case~7:
                goto case-2;
...
            case[1]:
                return 8;
```

After, C: only the three forms the issue names, `case "x":`, `case @"y":`, `case 'c':`, in a label only. `case$"z":`, `case"""r""":`, `goto case"x";`, and everything in the integer and array switches stay as they are today.

After, D: unchanged (today's output).

Why A: `is` and `not` already get a space in front of any operand, `case@N.K.V` already gets one, and only A also repairs `case> 9:`. In the run of thoenissen/Reihitsu#2115 the maintainer also chose the principle over the single case.

## Internal choices

- Owner and ID (for the draft after the answer): one new requirement, FMT-SPACE-033, in `sdd/specs/formatter/horizontal-spacing.md`. It goes at the end of FMT-SPACE-002's rule order, behind FMT-SPACE-032. Under B or C the rule is stated by token kind (`StringLiteralToken`, `CharacterLiteralToken`, plus `InterpolatedStringStartToken` and the raw-string literal kinds under B), not as a list of spellings. Alternative: widen FMT-SPACE-012's keyword list with `case`. Rejected because FMT-SPACE-012's exceptions (`return;`, `new()`) do not apply to `case`, and FMT-SPACE-012 holds statement keywords.
- Under A, the non-goal of the horizontal-spacing spec that lists "the `case` colon" stays as it is. The rule decides the gap behind `case`, not the gap in front of the label's colon.

## Follow-up candidates

- If the answer is B, C, or D, then `case>9:` becoming `case> 9:` (and `case<5:` becoming `case< 5:`) is a relational pattern that is spaced on one side only. It is outside the issue, and it is not an output question of this run unless A is chosen. File it as an `agent-filed` follow-up with the input `case>9:`, today's `case> 9:`, A `case > 9:`, B unchanged; recommend A.

## Changed requirements

_None yet._ The draft follows the answer.

## Examples for the tests

_None yet._

## Examples checked

- Shape-question input: `scripts/compile-fixture.sh /tmp/cls/g` compiled with 0 errors. `scripts/format.sh` on a copy produced only `case>9:` to `case> 9:` (and a missing final newline, which is the fixture file's own). A second run changed nothing.
- The `is` comparison (`o is"z"`, `i is(1)`, `i is-2`, `i is<5`, `a is[1]`, `o is{ }`, `o is not"x"`, `o is$"q"`) went through `scripts/format.sh`, and every gap got one space.
- Joins: `case⏎"x":`, `case⏎(1):`, `case⏎-2:`, and `goto case⏎(1);` went through `scripts/format.sh`, and every line break was kept.
