Role: spec author
Commit: 2f00728
Verdict: #973: spec written; #1298, #1300, #1350, #1452: no change in this round

The prompt passed on the maintainer's answer to output question 10 (option B) and listed its cases. That is the run's recorded decision (`00-lead.md`, answer 3), and I worked from it, not from the prompt's paraphrase. The prompt named no fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#973

### Changed requirements

- RH1003-001 — A non-constant chain of three or more parts is reported — changed (answer 3B). The head of a chain is an addition that is not flattened into an enclosing chain and that meets one of two conditions:
  - its own type is `string`, whatever it is then converted to (2A, unchanged);
  - its own type is not `string` and its converted type is `string`, meaning the context converts it implicitly (assignment, `return`, expression body).

  An explicit cast `(string)(…)` gives the addition no converted type of `string`, so it is not a head (same as `main`). Parts come from flattening nested additions whose own type is `string` or `dynamic`. Two new examples: the `string` side and the `dynamic`/`object`/cast side.
- RH1003-003 — Only the outermost chain is reported — clarified. The chain is reported on its head (RH1003-001). A `string` sub-chain under a `dynamic` addition of the chain is flattened into it and is not reported separately.
- RH1003-005 — An addition whose type is not `string` is one part — changed. "Not `string`" becomes "neither `string` nor `dynamic`". A nested `dynamic` addition is flattened.
- Change doc `sdd/changes/2026-11/rh1003-non-string-addition-one-part.md`. It stays Accepted, with these edits:
  - RH1003-003 is added to the affected requirements.
  - What and Why gain the `dynamic` case.
  - A new visible-output block covers the `dynamic` chain used as a `string`.
  - New Decision: "A `dynamic` chain used as a `string` keeps `main`'s output" (answer 3B), with the user-defined-type note from the auditor's hint, filed under decision 4.
  - Option A of question 10 is recorded as rejected.
- The rule page is unchanged, because the normal case reads the same.

For the implementer: three things must share one definition, as they do today through `IsStringExpression`:
- the head check;
- the nested check: an addition flattened into an enclosing head, through parentheses and `dynamic` additions;
- the flattening.

`main` read only the converted type in all three. That is why `main` reports `string u = "a" + name + "b" + d + "c";` twice: the sub-chain's parent `… + d` has the converted type `dynamic`.

### Examples for the tests

RH1003-001 (the two new `dynamic` examples, which cover both sides of the second head condition, FC-003). RH1003-003 (`u`: one diagnostic). RH1003-005 as before.

### Examples checked

- RH1003-001 `dynamic` examples, written as `fx09b/pos.cs` and `fx09b/neg.cs`, with markup stripped:
  - `scripts/compile-fixture.sh`: both compile.
  - `scripts/apply-fix.sh RH1003`: no provider, as expected (`Code fix: None`).
  - Harness on `main` (af11578, in worktree `scratchpad/mainwt`), `pos.cs`: reports every marked chain, and reports `u` a second time on `"a" + name + "b"`.
  - Harness on `main`, `neg.cs`: reports only `p`'s sub-chain, which matches the spec.
  - Harness on this head, `pos.cs`: only the two sub-chains of `t` and `u`. This is the defect the repair fixes.
- `fx09b/q.cs` (`string w = d + (x + y);`) compiles. `main` reports it, and this head does not. See the output question.

### Output questions

**Q11 — an `int` addition inside a `dynamic` chain used as a `string`** (RH1003-001, RH1003-005). This is not blocking: the spec is written on the recommendation.

Input:

```csharp
class C
{
    void M(dynamic d, int x, int y)
    {
        string w = d + (x + y);
    }
}
```

Real output on `main`:

```csharp
        string w = {|RH1003:d + (x + y)|};
```

Why it is in question: two answers each say something about this one input.
- Answer 1A says an `int` addition is one part, so `w` has two parts and is not reported.
- Answer 3B says a `dynamic` chain used as a `string` keeps `main`'s output, and `main` flattened every addition, so `w` would be reported.

Readings:
- **A (recommended):** RH1003-005 holds inside a `dynamic` chain too. `x + y` is computed first and adds one value, so `$"{d}{x}{y}"` would change the result. `w` is not reported. A three-part form stays reported, e.g. `string w = {|RH1003:d + (x + y) + "a"|};`.
- **B:** inside a chain whose own type is not `string`, every nested addition is flattened, which is `main`'s output. `string w = {|RH1003:d + (x + y)|};`.

Recommendation: A. It is how the spec is written now.

The explicit cast `string c = (string)("a" + d + "b");` is unreported on `main` and after the change. I read 3B ("keeps `main`'s output") as deciding it and did not ask about it. If the lead reads 3B as covering only implicit uses, it is a second question: report a cast `dynamic` chain or not.

### Internal choices

- The second head condition is stated for any own type converted to `string`, not for `dynamic` alone. The lead asked for exactly this side, and it keeps `main` for a user type with an implicit conversion as the head. Its nested additions stay one part (decision 4: rare, untested). Alternative: name `dynamic` only. That would drop the user-type head, which `main` reports.
- `main`'s double diagnostic on `u` becomes one diagnostic. RH1003-003 already decides this, so I listed it as a visible change but did not ask about it. Alternative: keep both diagnostics, which contradicts RH1003-003.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1298

No change in this round.

## thoenissen/Reihitsu#1300

No change in this round.

## thoenissen/Reihitsu#1350

No change in this round.

## thoenissen/Reihitsu#1452

No change in this round.

## Whole run

- `scripts/test.sh --project architecture`: 281 passed.
- Fixtures: `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/fx09/` and `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/fx09b/`.
- `main` worktree for the harness: `/tmp/claude-0/-home-user-Reihitsu/053b13c2-8d7a-57e0-96ab-80d0ea3e48f9/scratchpad/mainwt` (detached at af11578).

## Addendum — answer 4 (Q11)

The maintainer answered Q11 with A (`00-lead.md`, answer 4, head a59aeb1). The spec was already written on A. I made three edits:

- **Change doc:** a new Decision, "A non-`string` addition stays one part inside a `dynamic` chain". A new visible-output block shows that `main` reports both `w` and `z`, and that after the change `w` is not reported and `z` still is.
- **Spec:** RH1003-005 gains an example with `string w = d + (x + y);`, not reported, and `string z = {|RH1003:d + (x + y) + "a"|};`, reported. Tests derive from this example as well.
- **Fixture check:** `fx09c/q.cs` compiles (`scripts/compile-fixture.sh`). On `main`, the harness reports both lines.
