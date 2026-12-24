Role: spec author
Commit: 5a920d9 (production code equal to `main` 9d4b0ff)
Verdict: shape question

Two output questions decide the shape of the draft; no spec or change doc is written yet (`squad/roles/spec-author.md`, *Before the full draft*). Question 2 applies only if question 1 is answered A, but both can be asked in one message.

## Changed requirements

_None yet._ What each answer touches:

- 1A and 2A: RH5308-001, RH5308-002, RH5308-003, RH5308-004, and RH5308-008 change (each names a branch that is "itself" a conditional, or the parts of the construct), RH5308-007 loses its reason and is retired; a change doc is required. FMT-BREAK-018 and FMT-INDENT-020 already state the layout and keep their text, apart from sentences that point at what RH5308 reports.
- 1A and 2B: RH5308-001, RH5308-003, and RH5308-004 change; RH5308-007 stays and also covers the newly reported form; a change doc is required.
- 1B: no intended behavior changes and no change doc; RH5308-001 already states the non-report with its example `t`.

## Examples for the tests

_None yet._

## Examples checked

Fixtures outside the repository, each run under LF and CRLF, all compiled by `scripts/compile-fixture.sh`:

- Question 1, every line of the input, plus `var o = a ? (b ? 1 : 2) : 3;`, `var w = a⏎? b ? 1 : 2⏎: 3;`, a conditional behind a cast `(int)(b ? 1 : 2)`, and `(a ? b : c)⏎? 1⏎: 2`: `scripts/apply-fix.sh RH5308` reports and fixes only `w`. `scripts/format.sh` spreads `v`, `t`, `d`, `o`, and `w`, and keeps the operand, the argument, the cast, and the condition.
- Question 2, `x`, `y`: `scripts/apply-fix.sh RH5308`, with and without `--diagnostics-only`. `x` has one diagnostic, on the outer `?`; `y` has two, on the outer and the inner `?`. The *Before* blocks are its output.
- `z` (`a⏎? (b ? (c ? 1 : 2) : 3)⏎: 4`, two levels of parentheses) and `p` in a tuple: not reported today.
- The spread layouts of `v`, `t`, `d`, `z`, `x`/`y` (the same shape as `t`), and `p`: `scripts/apply-fix.sh --diagnostics-only RH5308` reports nothing, and `scripts/format.sh` leaves the conditionals unchanged (it only moves the `1` behind the comma of the tuple `p` to its own line, which is outside the conditional).
- Which diagnostic and fix each *After* shows is derived, not run: the change is not built.
- Corpus: a line search (`rg '^\s*[?:] \(.*\?.* : '`) over `src/` and a clone of `thoenissen/Scruffy` finds no parenthesized one-line conditional behind an operator that starts its line. It is a line search, not a syntax query.

## Output questions

**1 · RH5308 · Conditional expressions should be formatted correctly — a branch in parentheses that is a conditional on one line**

Input:

```csharp
class C
{
    int N(int i)
    {
        return i;
    }

    void M(bool a, bool b)
    {
        var v = a
                    ? (b ? 1 : 2)
                    : 3;
        var t = a
                    ? 1
                    : (b ? 2 : 3);
        var d = a
                    ? ((b ? 1 : 2))
                    : 3;
        var s = a
                    ? (b ? 1 : 2) + 1
                    : 3;
        var n = a
                    ? N(b ? 1 : 2)
                    : 3;
        var o = a ? (b ? 1 : 2) : 3;
    }
}
```

Before (`main`): nothing is reported. Without the parentheses, `v` and `t` are reported.

After, A (recommended): `v`, `t`, and `d` are reported at the inner `?`; `s`, `n`, and `o` are not.

```csharp
        var v = a
                    ? (b {|RH5308:?|} 1 : 2)
                    : 3;
        var t = a
                    ? 1
                    : (b {|RH5308:?|} 2 : 3);
        var d = a
                    ? ((b {|RH5308:?|} 1 : 2))
                    : 3;
```

The code fix gives:

```csharp
        var v = a
                    ? (b
                           ? 1
                           : 2)
                    : 3;
        var t = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
        var d = a
                    ? ((b
                            ? 1
                            : 2))
                    : 3;
```

The boundary is complete: a branch counts when nothing but parentheses, one pair or several, stands around its conditional, at any depth of nesting. A conditional that is only a piece of the branch (`s`, `n`) does not count, and a conditional written on one line as a whole (`o`) is still never reported.

After, B: nothing is reported, as today; the formatter alone spreads `v`, `t`, `d`, and `o`.

Why A: parentheses do not change what the reader has to parse, which is why the formatter already spreads both forms alike, and the rule already reports the form without them.

Requirements touched, for the lead and not for the message: RH5308-001, RH5308-003, FMT-BREAK-018, P11.

**2 · RH5308 · Conditional expressions should be formatted correctly — one diagnostic for the whole conditional, or one more for the part in parentheses (only if 1A)**

Input:

```csharp
class C
{
    void M(bool a, bool b)
    {
        var x = a ?
                1 :
                (b ? 2 : 3);
        var y = a ?
                1 :
                (b ?
                 2 :
                 3);
        var p = (a
                     ? (b ? 1 : 2)
                     : 3, 1);
    }
}
```

Before (`main`): `x` has one diagnostic, `y` has two with a fix each, `p` (in a tuple) has none.

```csharp
        var x = a {|RH5308:?|}
                1 :
                (b ? 2 : 3);
        var y = a {|RH5308:?|}
                1 :
                (b {|RH5308:?|}
                 2 :
                 3);
```

The fix of `x` leaves the part in parentheses on one line:

```csharp
        var x = a
                    ? 1
                    : (b ? 2 : 3);
```

After, A (recommended): one diagnostic for each of `x`, `y`, and `p`, on the first misplaced operator, as without parentheses. One fix lays out the whole conditional, and it is offered in a tuple and in a `for` header too.

```csharp
        var x = a {|RH5308:?|}
                1 :
                (b ? 2 : 3);
        var y = a {|RH5308:?|}
                1 :
                (b ?
                 2 :
                 3);
        var p = (a
                     ? (b {|RH5308:?|} 1 : 2)
                     : 3, 1);
```

```csharp
        var x = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
        var y = a
                    ? 1
                    : (b
                           ? 2
                           : 3);
        var p = (a
                     ? (b
                            ? 1
                            : 2)
                     : 3, 1);
```

After, B: the part in parentheses has a diagnostic and a fix of its own. `x` and `y` have two diagnostics each; the outer fix leaves the part in parentheses as written, the inner fix spreads it, and Fix All gives the same result as A. `p` is reported, and no fix is offered in a tuple or a `for` header.

```csharp
        var x = a {|RH5308:?|}
                1 :
                (b {|RH5308:?|} 2 : 3);
        var y = a {|RH5308:?|}
                1 :
                (b {|RH5308:?|}
                 2 :
                 3);
        var p = (a
                     ? (b {|RH5308:?|} 1 : 2)
                     : 3, 1);
```

Why A: the form with parentheses then behaves exactly like the one without, and one fix finishes the conditional. It changes one earlier decision: since the change that made the layout fixes keep the code inside their parts, the fix of `x` keeps the part in parentheses on one line.

Requirements touched, for the lead and not for the message: RH5308-003, RH5308-004, RH5308-007, SHARED-FIX-001, SHARED-FIX-013. The earlier decision is change 7 of `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`, whose *After* shows this `x`. A third reading — report only the outer `?` of `x` and keep its fix as today — is not an option: once applied, the fix would leave a newly reported conditional behind, against SHARED-FIX-001.

## Internal choices

- Asked as a shape question before the draft instead of drafting on A: the answers decide whether a change doc exists at all and whether RH5308-007 survives. Alternative: draft on 1A and 2A and rewrite on another answer.
- `o`, a nested conditional written on one line as a whole, is no question of its own: RH5308-001 already decides it for both forms and the issue does not ask to change it. It appears in question 1 only as the neighbour of the boundary.
- The issue proposes under B to state the non-report on the rule page. Recommendation: leave the page alone under B, since RH5308-001 states it already and the page does not carry exceptions. Whether A changes the page is decided with the draft.

## Follow-up candidates

_None._
