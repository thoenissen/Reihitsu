Role: spec author
Commit: 66188c0
Verdict: change doc written

The prompt carried no intended fix or hoped-for verdict beyond the issue itself. The issue's comment recording "option A" carries the agent footer, so it is agent text (`sdd/policy.md`, *Issue intake*); the change doc lists every visible output change for the lead's output-question batch.

Premise checked: `scripts/apply-fix.sh RH3004` on 66188c0 turns `N(static delegate (int x) { return x + 1; });` into `N((int x) => x + 1);` under LF and CRLF, so the fix drops `static` as the issue says. `static async` and `async static` both lose `static` too, and only `async` is kept. A caller reaches the case: the RH3004 code fix on any `static` anonymous method with a parameter list. `static delegate` and `static (…) =>` need the same language feature ("static anonymous function", C# 9; CS8400 under C# 8 for the input), so the kept keyword needs no newer language version than the input.

Change doc: `sdd/changes/2026-11/rh3004-keeps-static.md` (Status: Draft), with four visible output changes: expression body, block body (the block moves under `(` behind `static`, FMT-INDENT-028), `static async` and `async static` (order kept), and a comment over several lines in the parameter list (RH3004-011). Rule page not changed: its example has no modifier, and keeping a modifier is not the normal case of what is reported or how to fix it.

## Changed requirements

- RH3004-003 — The fix writes a lambda — changed: the lambda has `static` when the anonymous method was `static`, `async` when it was `async`, both in the order written; Why extended; a second example with `static`, `static async`, and `async static`.
- RH3004-006 — The lambda is laid out as the formatter lays it out — clarified: the anchor is `async` or `(`, also behind `static` (FMT-INDENT-028, already in `Uses`).
- RH3004-008 — A string or a comment that spans lines withholds the fix — clarified: "first token (`static`, `async`, or `delegate`)".
- RH3004-009 — A directive or disabled text in the anonymous method withholds the fix — clarified: same wording.
- RH3004-011 — A comment over several lines in the parameter list keeps its later lines — changed: the parameter list stands behind the lambda's last modifier and one space when the anonymous method was `static` or `async`; new `static` example.

No requirement added or retired; `requirement-ids.txt`, `Uses`, code owners, and `sdd/specs/README.md` unchanged.

## Examples for the tests

- RH3004-003: the new second example (`a` static expression body, `b` static block body, `c` `static async`, `d` `async static`). The issue's own input (`N(static delegate (int x) { return x + 1; })` → `N(static (int x) => x + 1)`) is change-doc entry 1 and the issue's "Done when" asks for exactly it as a code-fix test; it is the same shape as `a`.
- RH3004-011: the new `static` example with `/* first` … `second */` (column 53).
- Both qualifier sides of RH3004-003 are covered: without a modifier by the existing first example (`a`, `b`), with one by the new example. The test class is a `BatchCodeFixTestsBase`, so the four-diagnostic example also fits a Fix All scenario.

## Examples checked

- RH3004-003 (new example): input via `scripts/apply-fix.sh RH3004` — parses, 4 diagnostics reported, today's fix drops `static` in all four (as the change doc's "before" shows). Output via `scripts/format.sh` twice on a copy — unchanged (formatter-stable). `scripts/compile-fixture.sh` — input and output compile.
- RH3004-011 (new example): input via `apply-fix.sh` — today gives `(int x /* first` with `second */` in column 53; output via `format.sh` twice — unchanged; `compile-fixture.sh` — both compile.
- Change-doc entries 1–4: "before" taken from `apply-fix.sh` on 66188c0, "after" checked with `format.sh` twice (unchanged) and `compile-fixture.sh` (compile). `static  (` with two spaces and `async  static  (` are normalized to one space by the formatter, so the "one space" in RH3004-011 holds whatever spacing the input had.
- `scripts/test.sh --project architecture`: 281 passed.

## Output questions

None beyond the visible output changes the change doc lists (entries 1–4), which the lead asks as one output question with the change doc. Entry 3 holds the only sub-choice the issue does not name: whether `async static delegate` keeps its order (`async static () =>`, recommended, as written) or is written as `static async () =>`. Recommendation: keep the order as written; nothing in the repository decides an order for lambda modifiers.

## Internal choices

- RH3004-003 is widened in place rather than a new requirement added for `static`: it is the same decision (the fix carries over the anonymous method's modifiers) with the same reason. Alternative: a new RH3004-012 for `static`.
- The requirement names `static` and `async` and claims no completeness: it does not say these are the only modifiers an anonymous method can have.
- RH3004-008/-009 wording ("first token (`static`, `async`, or `delegate`)") is a clarification of what "its first token" already covered; no behavior changes there.
- Rule page left alone (see above).

## Follow-up candidates

_None._
