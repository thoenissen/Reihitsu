Role: spec author
Commit: 4aec942
Verdict: change doc written

## Changed requirements

- RH2004-007 — The fix adds `public` to an operator or conversion operator — added (`sdd/specs/analyzer/RH2004.md`, ledger `sdd/specs/requirement-ids.txt`).
- RH2004-006 — The fix adds the default accessibility — clarified: its coverage sentence now names RH2004-007 as the requirement for operators and conversion operators; no behavior change.
- Non-goal added to `RH2004.md`: the other modifiers a user-defined operator requires, such as `static`; the fix adds only the accessibility.
- Change doc: `sdd/changes/2026-12/rh2004-operator-public.md`, `Status: Draft`, three visible output changes (code-fix results), all `private` → `public`.
- Rule page `documentation/rules/RH2004.md`: left unchanged. A reported operator never compiles (CS0558 / CS9308), so the page's normal-case advice ("add the default accessibility ... `private` for members") stays true for code people build; the change doc says so.

## Examples for the tests

RH2004-007 (three before/after examples: struct operator + implicit/explicit conversion operators; `checked` operator + instance `+=` + instance `++` in a class; extension-block operator with documentation comment and attribute list). The condition is the syntax kind (`OperatorDeclarationSyntax`, `ConversionOperatorDeclarationSyntax`); the other side of the qualifier is already covered by RH2004-006 (methods get `private`), RH2004-003 (explicit interface operators not reported), and RH2004-004 (interface operators not reported).

`scripts/test.sh --project architecture` currently fails exactly one test: `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered` — "RH2004-007: no test covers it". Everything else passes (281). The covering test is the test implementer's.

## Examples checked

Fixtures written outside the repository under `/tmp/rh2004op/ex/in` (inputs) and `/tmp/rh2004op/ex/out` (expected outputs), one file per example.

- RH2004-007 example 1 (`Ex1.cs`): `compile-fixture.sh` on the input — only CS0558 x3 (the defect the change addresses); on the output — compiles. `apply-fix.sh RH2004` on the input (main code) — `fixed`, LF and CRLF, diff identical to the example's output except `private` where the example shows `public`. `--diagnostics-only` spans: `-` at (3,23), `operator` at (5,21) and (7,21) — match the markup.
- RH2004-007 example 2 (`Ex2.cs`): input — CS0558 x1 (`checked -`), CS9308 x2 (`+=`, `++`); output compiles. `apply-fix.sh` today — `fixed`, only `private`/`public` differs. Spans `-` (5,31), `+=` (7,19), `++` (11,19) — match the markup.
- RH2004-007 example 3 (`Ex3.cs`): input — CS0558 x1; output compiles. `apply-fix.sh` today — `fixed`, the modifier lands behind the documentation comment and the attribute list, only `private`/`public` differs. Span `+` (13,27) — matches.
- `apply-fix.sh RH2004` on the expected outputs: `no-diagnostic` for all 6 arms.
- Wider sweep on main (`/tmp/rh2004op/today`): record, record struct, `extern static` operator, and the forms above all get `private` today with the same placement; every `public` variant compiles.

## Output questions

The three visible output changes of the change doc (code-fix results, `private` → `public`) are the lead's to turn into output questions. Fact for the lead: issue thoenissen/Reihitsu#1435 cites a maintainer decision (thoenissen/Reihitsu#1254 Q1, option A, round 7b of thoenissen/Reihitsu#912, 2026-10-20) that the fix adds `public` for operators; that decision is recorded only in comments that carry the agent footer (bookkeeping of a maintainer answer). Whether it covers the instance compound assignment / increment / decrement operators (CS9308, example 2) and extension-block operators (example 3), which that question did not show, is the lead's call under the answered-pattern rule; the stated reason ("the only valid accessibility") gives exactly one output for them.

_No other output question._

## Internal choices

- A new requirement RH2004-007 rather than a fourth bullet in RH2004-006 — different decision, different `Why:` (no default exists; the only legal accessibility). Alternative: widen RH2004-006's list and coverage sentence.
- The condition stated by syntax kind (operator declaration, conversion operator declaration), with the operator forms only as explanation. Alternative: list the forms as the condition.
- Non-goal "the fix adds only the accessibility" (no `static` added). Today's fix already adds only one modifier; RH2004-007's placement sentence keeps the other modifiers as they are, so this records no new behavior.
- Rule page left unchanged (see above). Alternative: add "and `public` for operators" to *How to fix it*.

## Follow-up candidates

_None._
