Role: spec author
Commit: 7c2999d7ec131c1e5537d1e4202ebef85438f3e0
Verdict: #1559: shape question; #1550: change doc written

The prompt carried no intended fix or suspected cause. Both issues were read through `gh api` with their comments. The maintainer decisions recorded there (summarized in `00-lead.md`) were taken as the answers, following the lead's decision 1.

## thoenissen/Reihitsu#1559

Only the shape question below is written. No spec diff or change doc exists yet. The full draft follows the answer.

### Facts established (`scripts/format.sh` and `scripts/apply-fix.sh --diagnostics-only` at the commit above)

- The space behind a switch label's colon in front of an empty statement is removed by the no-space-before-`;` rule (FMT-SPACE-004): `case 2: ; break;` gives `case 2:; break;`, `case string s:  ;` gives `case string s:;`, and `case 1:;break;` is kept. No rule decides the gap behind a label's colon in front of any other token; FMT-SPACE-002 collapses it.
- A labeled statement (goto label) has the same gap, decided the same way: `K: ;` gives `K:;`, and `L:;` is kept. Behind a goto label, a statement that is not empty keeps the gap as written: `L:M();` and `K: M();` are both kept. Behind a switch label, the first statement that is not empty starts its own line (FMT-BREAK-035), so only the empty statement stays on the label's line.
- **RH6003 · Semicolons must be spaced correctly** reports the space in `case 1: ;`, `default: ;`, and `L: ;` (one diagnostic each, on the space). It does not report `case 1:;` or `L:;`. Once the formatter writes `case 1: ;`, RH6003 would report the formatter's output, and its fix would delete the space that the next format writes again.
- Corpus (`src/`, `thoenissen/Scruffy`): no file holds a label's colon followed by an empty statement.

### Output questions

These are shape questions. The full draft (requirement scope, change doc, and the RH6003 requirement) depends on the answers. Question 2 is asked now and not later, because its answer decides whether this run changes an analyzer spec.

**1 · Formatter — a goto label in front of an empty statement**

The switch-label case is already decided (`case 1:;` → `case 1: ;`). The question is whether a goto label's colon follows it.

Input:
```csharp
class C
{
    void M()
    {
        goto L;
        L:;
        K: ;
        J:M();
        I: M();
    }
}
```

Before (`main`):
```csharp
class C
{
    void M()
    {
        goto L;
        L:;
        K:;
        J:M();
        I: M();
    }
}
```

After, A (switch labels only; goto labels unchanged):
```csharp
class C
{
    void M()
    {
        goto L;
        L:;
        K:;
        J:M();
        I: M();
    }
}
```

After, B (recommended; every label's colon, switch label and goto label alike):
```csharp
class C
{
    void M()
    {
        goto L;
        L: ;
        K: ;
        J:M();
        I: M();
    }
}
```

In both options, `J:M();` and `I: M();` stay as written. The question covers only an empty statement behind a label. Under A, `case 1: ;` and `K:;` are spaced differently behind the same kind of colon.

Why B: an empty statement behind a goto label is the same pair of tokens as behind a switch label, a label's colon and a lone `;`. Spacing them alike keeps `case 1: ;` and `L: ;` consistent.

**2 · RH6003 · Semicolons must be spaced correctly — the space between a label's colon and an empty statement**

Input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: ;
                break;
        }
    }
}
```

Before (`main`): reported on the space in front of the `;` of `case 1: ;`. The fix gives `case 1:;`.

After, A (recommended): not reported, so no fix is offered. The same holds for a goto label (`L: ;`) if question 1 is answered B.

After, B: still reported. The fix gives `case 1:;`, and formatting puts the space back.

Why A: the formatter writes this space, and a warning that asks to remove it would never go away.

### Internal choices

- The space will be stated by its cause: the left token is a label's colon (with the scope that question 1 sets), and the right token is the `;` of an empty statement. It will not be written as a list of label kinds. A `default:` label and a pattern label with `when` are switch labels and fall under the requirement (`default:;` and `case int i when i > 0:;` give the same `:;` today). The alternative, a list of label kinds, was rejected.

### Follow-up candidates

- **Formatter — an empty statement behind another token on its line.** FMT-SPACE-004 also removes the space in front of an empty statement that is not behind a label: `M(b, o); ;` gives `M(b, o);;`, `while (b) ;` gives `while (b);`, `for (;;) ;` gives `for (;;);`, `lock (o) ;` gives `lock (o);`, `do ; while (b);` gives `do; while (b);`. It is outside the issue, which names a label's colon. It does not damage user code. Corpus: no hit (the `while (…);` lines in `src/` and `thoenissen/Scruffy` end `do` statements). It is a rare shape, so it goes to the deferred register.

## thoenissen/Reihitsu#1550

### Changed requirements

- FMT-SPACE-024 — One space behind a modifier or prefix keyword in front of its operand — changed: the `ref` and the `readonly` of a `ref` type get the space wherever the type stands, which includes a declaration's type, and a joined gap is decided the same way (FMT-BREAK-066). The bullet that kept the author's gap for the `ref` type of a local, a `foreach` variable, a field, and a return type is removed. A new example covers a field, a property, an indexer, a method, a local, a `scoped` local, a `foreach` variable, a local function, a delegate, an array built on the tuple type, and a wrapped `ref`. The output of the second example (the local `r`) now has the space.
- FMT-SPACE-038 — One space behind a declaration's modifier in front of a tuple type — clarified (wording only): a declaration's `ref`/`ref readonly` gets the space from FMT-SPACE-024 and no longer keeps its gap.
- Header `Uses` of `formatter/horizontal-spacing.md`: FMT-BREAK-066 added.
- Change doc: `sdd/changes/2026-12/ref-type-tuple-spacing.md` (Status: Draft). Its visible output changes are the ones the maintainer already answered (question 6 row c, question 7 row i). It adds the RH3202 code-fix result as a consequence. No rule page changes.

### Examples for the tests

FMT-SPACE-024: the new third example (declarations, `scoped`, `foreach`, local function, delegate, array, wrapped `ref`), and the changed output line of the second example.

Tests that currently pin the kept gap and that the change makes stale (the test implementer updates them): `tests/Reihitsu.Formatter.Test/Regression/Spacing/PrefixKeywordSpacingTests.cs` around lines 1116–1134 (fields, property, method, locals, `foreach` with `ref`/`ref readonly`), and `tests/Reihitsu.Formatter.Test/Regression/Spacing/HorizontalSpacingRequirementTests.cs` around lines 1644/1671 (the second FMT-SPACE-024 example). Line 226 of `ModifierTupleTypeSpacingTests.cs` (`public ref readonly(int, int) N()`) is in the same class of inputs. Also search the join tests of FMT-BREAK-066 for `ref(` behind a joined `ref`.

### Examples checked

- FMT-SPACE-024, new example: input in `/tmp/fx/s1/in`. `scripts/compile-fixture.sh` shows it compiles. `scripts/format.sh` on a copy matches the example's output everywhere except the `ref`/`readonly` gaps in front of `(`, which today are tight (and the wrapped `ref` is joined to `ref(int, int) w`). The output with the spaces compiles, and `scripts/format.sh` keeps it unchanged (stable today, since the gap is kept). RH6001, RH6003, RH6006, and RH6021 (`apply-fix.sh --diagnostics-only`) report nothing on it.
- FMT-SPACE-024, second example: only the output line of the local `r` changed. Its input and the other output lines are unchanged and already covered by existing tests.
- Change doc, RH3202 example: `scripts/apply-fix.sh RH3202` on the input gives the "Before" shown (`ref(int, int) M()` with a block body). The input compiles (`compile-fixture.sh`).
- `scripts/test.sh --project architecture`: 331 passed.

### Output questions

_None._ Both visible changes are answered by the maintainer's recorded decisions. The `scoped` local, the array built on the tuple type, the indexer, and the delegate follow the answered pattern "as for a parameter": a parameter's `ref` already gets the space in front of any `(`, including `ref (int, int)[]`.

### Internal choices

- The `ref` type keywords stay in FMT-SPACE-024 as a changed bullet, stated by the keyword of the `ref` type, not as a new requirement and not in FMT-SPACE-038. The `ref` of a lambda's return type was already decided there by the same cause, and FMT-SPACE-038 is about a declaration's modifiers. Alternative: a new requirement listing declaration kinds.

### Follow-up candidates

_None._ The gap inside a non-tuple `ref` type (`ref⏎int q`) is already with thoenissen/Reihitsu#2117.

## Whole run

- Files written: `sdd/specs/formatter/horizontal-spacing.md`, `sdd/changes/2026-12/ref-type-tuple-spacing.md`, and this handover.
- Fixtures are under `/tmp/fx/` (outside the repository).
