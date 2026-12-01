Role: spec author
Commit: 56b7837
Verdict: spec written

Clarification of existing behavior: no change doc (`sdd/README.md`, *When a change doc is required*). `main` already gives the issue's option A. A coordinator comment on the issue (agent text) said the same thing and expected the run to close the issue. I set that comment aside and checked the behavior myself by formatting fixtures at 56b7837 (below). No rule page changes: RH5111 does not report compound assignments (RH5111 non-goals), and nothing reported changes for the user.

## Changed requirements

- FMT-BREAK-047 — An assignment joined inside an argument does not wrap its argument list — added (clarification; ledger line inserted after FMT-BREAK-046; placed in `sdd/specs/formatter/line-breaks.md` right after FMT-BREAK-016)
- FMT-BREAK-012 — A list is on one line or one element per line — clarified: one sentence in the first bullet says whether an element spans several lines is judged after the joins of FMT-BREAK-015 and FMT-BREAK-047. No behavior change.

## Examples for the tests

- FMT-BREAK-047: both examples. Example 1 holds the positive side: wrap in front of `+=`, wrap behind `+=`, `=` in the last argument, and `??=` inside a nested call's argument list. Example 2 holds the other side of each qualifier: a line break between arguments, a comment in front of the operator, and a multi-line value. The two qualifiers I verified that have no example in the spec are a constructor initializer (`: base(x⏎+= 1, y)` becomes `: base(x += 1, y)`) and an object creation (`new D(x⏎+= 1, y)` becomes `new D(x += 1, y)`). Parenthesized `M((x⏎+= 1), y)` becomes `M((x += 1), y)`, and `L(v => v⏎+= 1, y)` becomes `L(v => v += 1, y)`. Each should be a regression test with the idempotency check (the issue asks for that).

## Examples checked

- FMT-BREAK-047 example 1 and example 2: I wrote each input and output as its own file under the scratchpad and ran `scripts/format.sh` twice on a copy. Pass 1 matched the outputs (the only difference was the missing final newline, which is the cleanup phase's), pass 2 reported `Formatted 0 of 2 file(s)`, and `scripts/compile-fixture.sh` reported `2 compiled, 0 with errors` for the inputs and the same for the outputs.
- `scripts/test.sh --project architecture`: 281 passed and 1 failed, as expected: `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered` reports `FMT-BREAK-047: no test covers it`. The test implementer's tagged test fixes this. Every structure and consistency test passes (IDs, ledger, Uses).

## Output questions

_None._ Today's output is the issue's option A. That output looks right, matches FMT-BREAK-015's Why ("a list that was multi-line only because of such a wrap is laid out as the one-line list it becomes"), and matches FMT-BREAK-016's parameter-list example. Option B would be a change from today's output, and nothing in the specs asks for it.

## Internal choices

- Scope is one case, not a principle. FMT-BREAK-047 covers only the joins FMT-BREAK-016 makes around an assignment expression's operator inside an argument. The alternative was a general rule: "a list is judged after every join inside its elements". That rule would put the member-access sibling (follow-up below) in question, because today it gives a different output. That would widen the run beyond the tests lane and beyond the issue. Recommend the one-case scope.
- It is a new requirement rather than more text in FMT-BREAK-012, so tests can tag the decision on its own. The alternative was to extend FMT-BREAK-012's bullet with the whole rule. The pointer sentence added to FMT-BREAK-012 keeps the two requirements linked.
- Attribute argument lists and parameter lists are left out. An assignment expression cannot compile in an attribute argument. A parameter's default `=` is already covered by FMT-BREAK-015 and FMT-BREAK-016 (FMT-BREAK-016's example).

## Follow-up candidates

**Formatter: a member access split inside one argument keeps its argument list multi-line after the join**

Input:
```csharp
class E
{
    public int B;
}

class C
{
    void M(int a, int b)
    {
    }

    void N(E e, int y)
    {
        M(e.
            B, y);
        M(e
            .B, y);
    }
}
```

Real output (at 56b7837): the member access is joined (FMT-BREAK-020, SHARED-CHAIN-003), but the list stays one argument per line:
```csharp
        M(e.B,
          y);
        M(e.B,
          y);
```

Why it looks wrong: no line break is left between the arguments, and no argument spans lines. Every other join inside an argument that I checked leaves its list on one line: assignment operator (FMT-BREAK-047), lambda `=>` (FMT-BREAK-041), cast, `is`, argument list and element access (FMT-BREAK-039/040), `out`/named-argument wraps (FMT-BREAK-015). Requirements involved: FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-020, SHARED-CHAIN-003.

Reading A (recommended, consistent with the other joins): `M(e.B, y);`
Reading B (today): `M(e.B,⏎  y);`

Callers reach it through whole-document formatting and the CLI.
