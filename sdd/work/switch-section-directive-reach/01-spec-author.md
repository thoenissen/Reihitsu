Role: spec author
Commit: 6ad891b
Verdict: change doc written

Change doc: `sdd/changes/2026-12/switch-section-directive-reach.md` (Draft). Spec: `sdd/specs/formatter/switch-case-braces.md`.

## Changed requirements

- FMT-SWITCH-010 — A section whose braces a directive could break is left unbraced (was: "A section with a directive is left unbraced") — changed. The condition on a directive in the trivia of a label or statement is unchanged. New: any conditional directive between two tokens of the section, and an `#if` directly behind a section that ends in an `if` without `else` or in a `try`, on the terms FMT-STRUCT-003 states for a body. FMT-STRUCT-003 is added to `Uses`. The sentence that a directive inside a statement never blocks is now limited to directives that are not conditional.
- No new or retired ID; the ledger is unchanged.

## Examples for the tests

FMT-SWITCH-010, seven examples: the old one, a group inside a block and an argument list (with the `#pragma` side), the section boundary, a label, `#if` behind a `try` and behind an `if` without `else`, the other side of that condition, and an `#else` of a group that starts in front.

No example in another spec, and no switch section with a nested conditional directive in the test projects searched (`tests/`, raw-string fixtures), becomes stale.

## Examples checked

All with `scripts/compile-fixture.sh`, once as written and once with `#define X` in front, and `scripts/format.sh` on `6ad891b`:

- Every input compiles in both builds.
- Today's output of the boundary, label, and behind-`try`/`if` examples does not compile with `X` (CS1513; CS1002/CS1525; CS1513/CS8641). Today's output of the other examples does.
- Every output the spec shows compiles in both builds.
- "The other side" and "a group that starts in front of section 1": today's output is the example's output already.
- The other outputs are not built yet. Their braced sections are today's output; their unbraced sections are today's output of the same section in a switch that FMT-SWITCH-011 leaves unbraced (a cross-section `goto` was added for the run).
- RH5205 (`scripts/apply-fix.sh`): the change doc's input and before are the run's; the after was derived the same way and compiles.
- The RH7501 fix keeps the code around the `break` as written, so a neighbouring section with a nested directive does not change.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

The change doc lists the changed outputs. The maintainer's recorded decision in `sdd/changes/2026-12/brace-embedded-statements.md` ("What cannot be formatted safely is not formatted": a further shape of this kind needs no question of its own, also where the braces would do no harm) gives option A of question 1. Whether that resolves question 1 is the lead's to decide; it was given for bodies of statements.

**1 · Formatter · braces around a switch section with an `#if` inside or directly behind it**

Input:
```csharp
switch (a)
{
    case 1:
        if (b)
        {
#if DEBUG
            N(1);
#endif
            N(2);
        }
        break;
    case 2:
        N(3);
        N(4);
        break;
}
```

Before (`main`):
```csharp
switch (a)
{
    case 1:
        {
            if (b)
            {
#if DEBUG
            N(1);
#endif
                N(2);
            }
        }
        break;

    case 2:
        {
            N(3);
            N(4);
        }
        break;
}
```

After, A (recommended):
```csharp
switch (a)
{
    case 1:
        if (b)
        {
#if DEBUG
            N(1);
#endif
            N(2);
        }
        break;

    case 2:
        {
            N(3);
            N(4);
        }
        break;
}
```
The same holds for every conditional directive inside the section, and for an `#if` directly behind a section that ends in an `if` without `else` or in a `try`. An `#if` behind any other section, such as one that ends in `break`, and a `#pragma` inside a statement keep the braces. The list is complete.

After, B: this input as before; only the groups that really end the section or continue its statement in another build are left alone. That needs a parser for the uncompiled code.

After, C: the shape is declared unsupported. The file is left unchanged, and the CLI reports, for example:
`error: A.cs(9,1): unsupported syntax: a conditional directive inside or directly behind an unbraced switch section. The file was left unchanged.`
No code fix that has the formatter lay out this switch is offered any more. It would be declared in a change of its own.

Why A: braces around such a section can break the other build, and only that build's code tells whether they do.

C deletes no special case that exists today; the check for a directive in front of a statement stays for `#pragma`. It only saves the two new conditions, and it refuses files with an ordinary `#if DEBUG`.

**2 · Formatter · braces around a section whose local or label another build uses in another section**

Not one of the issue's two shapes, but the same damage: today's output does not compile in the other build (CS0103 for the local, CS0159 for a label). FMT-SWITCH-011 and FMT-SWITCH-014 leave the switch alone when the using section is compiled; FMT-PIPE-003 demands it for every rewrite. No spec text covers it, and none was written. Damages user code: yes. No corpus hit. If it is not taken into the run, it is a follow-up candidate that passes the filter.

Input:
```csharp
switch (a)
{
    case 1:
        int y = 1;
        N(y);
        break;
#if X
    case 2:
        y = 2;
        N(y);
        break;
#endif
}
```

Before (`main`):
```csharp
switch (a)
{
    case 1:
        {
            int y = 1;

            N(y);
        }
        break;
#if X
    case 2:
        y = 2;
        N(y);
        break;
#endif
}
```

After, A (recommended): a section that directly declares a local or a label stays unbraced when a conditional directive stands anywhere else in the same switch; the other sections are braced.
```csharp
switch (a)
{
    case 1:
        int y = 1;

        N(y);
        break;
#if X
    case 2:
        y = 2;
        N(y);
        break;
#endif
}
```
The neighbours: with `N(1); N(2);` instead of the local, section 1 is braced; with a `#pragma` instead of the `#if`, it is braced too. The cost: section 1 also loses its braces when the code in the `#if` does not use `y`.

After, B: as before; the other build can break.

Why A: the braces hide the local from code the formatter does not read.

## Internal choices

- One requirement (FMT-SWITCH-010) instead of new ones: all conditions share one cause and one reason. Alternative: one requirement per condition.
- The definitions of "ends in" and "directly behind" are referenced from FMT-STRUCT-003, not restated.
- Only the affected section stays unbraced, as the requirement already said. Alternative: the whole switch.
- A conditional directive inside a label counts. The issue does not name it; the output on `main` breaks the other build there (spec example with `b ? 3`).
- No rule page changes: no rule reports section braces.
- `sdd/formatter-architecture.md` names `SectionCarriesDirectives` as a guard of `SwitchCaseBracePhase`; left alone, since it depends on the names the code ends up with.

## Follow-up candidates

_None._ Question 2 becomes one if the lead keeps it out of the run.
