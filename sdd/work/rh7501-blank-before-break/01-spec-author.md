Role: spec author
Commit: 247e3b2
Verdict: shape question

The whole spec diff depends on the answers below: with Q1 = B, the run only records today's behavior in RH7501-004 (a clarification, no production change); with Q1 = A, RH7501-004 gains a stated exception to SHARED-FIX-006 (*Blank lines*) and the change doc lists a changed code-fix result, and Q2 decides where that exception stops. No change doc and no spec diff are written yet.

The issue (thoenissen/Reihitsu#1437, `agent-filed`) says the maintainer already chose option A in thoenissen/Reihitsu#1305 Q10 / thoenissen/Reihitsu#912 round 8 item 22a. Those comments carry the agent footer, so they are agent text, not a maintainer decision (`sdd/policy.md`, *Issue intake*); I treated the target behavior as a proposal and did not rely on it.

## Changed requirements

None yet. The requirement in question is RH7501-004 (its first condition and its last sentence, "This requirement does not decide the fix for a `break` with a blank line in front of it"); SHARED-FIX-006 (*Blank lines*) and SHARED-BLANK-004 are the neighbours it has to agree with.

## Examples for the tests

None yet.

## Examples checked

- Inputs of Q1 and Q2, plus two blank lines, a `break` alone after a blank line, and comment / blank / comment / `break` (six fixtures): `scripts/apply-fix.sh RH7501 /tmp/rh7501/in` gives `fixed (1 action(s), 1 iteration(s))` for every one under LF and CRLF, and in every one the `break`'s whole leading trivia (blank lines and comments) moves behind `}` as written. `scripts/compile-fixture.sh /tmp/rh7501/in`: 6 of 6 compile.
- `scripts/format.sh` on today's result (`}`, blank line, `break;`) and on the Q1 A result (`}` directly over `break;`): the formatter changes neither one apart from the file's final line break. So both shapes are stable under the formatter. Which one the fix produces is not a formatter question.

## Output questions

Reachability: the RH7501 code fix reaches the case directly. The input is common: RH5010 asks for a blank line in front of a `break` that follows another statement inside a block (SHARED-BLANK-004 exempts only a `break` the section owns directly). So any section that satisfies RH5010 and that RH7501 reports has this blank line.

**1 · RH7501 · Break statements should not be inside explicit switch case blocks: a blank line in front of the `break`**

Input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();

                    break;
                }
        }
    }

    void A()
    {
    }
}
```

Before (`main`):
```csharp
        switch (x)
        {
            case 1:
                {
                    A();
                }

                break;
        }
```

After, A (recommended): the fix removes the blank lines in front of the `break`, all of them when there are two or more, and also when the `break` is the block's only statement (blank line behind `{`):
```csharp
        switch (x)
        {
            case 1:
                {
                    A();
                }
                break;
        }
```

After, B: as Before. The blank line moves with the `break`.

Why A: the blank line that RH5010 asks for separates the `break` from the work inside the block. Behind the brace the brace does that job, and A gives the shape RH7501's own rule page and the formatter's braced sections show.

Neighbour (the same under both options): without the blank line in the input, the fix already gives the A shape today.

**2 · RH7501 · Break statements should not be inside explicit switch case blocks: comments and blank lines in front of the `break` (only if 1 = A)**

Input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();

                    // leave the section
                    break;
                }

            case 2:
                {
                    A();
                    // about A

                    break;
                }
        }
    }

    void A()
    {
    }
}
```

Before (`main`):
```csharp
            case 1:
                {
                    A();
                }

                // leave the section
                break;

            case 2:
                {
                    A();
                }
                // about A

                break;
```

After, A (recommended): a comment moves with the `break` only when no blank line separates it from the `break`. A comment above a blank line stays in the block, and the blank lines between it and the `break` go:
```csharp
            case 1:
                {
                    A();
                }
                // leave the section
                break;

            case 2:
                {
                    A();
                    // about A
                }
                break;
```

After, B: everything in front of the `break` moves with it as written, and only the blank lines directly behind the brace go:
```csharp
            case 1:
                {
                    A();
                }
                // leave the section
                break;

            case 2:
                {
                    A();
                }
                // about A

                break;
```

After, C: everything in front of the `break` moves with it, and every blank line among it goes:
```csharp
            case 1:
                {
                    A();
                }
                // leave the section
                break;

            case 2:
                {
                    A();
                }
                // about A
                break;
```

Why A: a comment that a blank line separates from the `break` describes the code above it, not the `break`, so it stays with that code. A cuts the comments at the last blank line in front of the `break`, which is a cheap check.

Further case for the same answer: `A();`, blank, `// first`, blank, `// second`, `break;`. Under A, `// first` stays in the block below a blank line, and `// second` and `break;` move directly behind `}`. Under B, `// first`, the blank line, `// second`, and `break;` move. Under C, `// first`, `// second`, and `break;` move with no blank line.

## Internal choices

- I am asking the shape questions before writing anything, not writing a change doc on the issue's target. The alternative was to draft RH7501-004 on the issue's proposed outcome (Q1 = A), but that draft has to be thrown away if the answer is B. Q2 has to be answered before the requirement's condition can be stated.
- If Q1 = A, the exception goes into RH7501-004 as a named exception to SHARED-FIX-006 (*Blank lines*): the blank line in front of the moved `break` counts as part of the code the diagnostic is about. SHARED-FIX-006 itself stays unchanged. The alternative is a new shared carve-out, but no other rule needs it.

## Follow-up candidates

_None._
