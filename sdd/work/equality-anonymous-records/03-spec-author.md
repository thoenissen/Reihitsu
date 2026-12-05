Role: spec author
Commit: 88bee9e29cbda23cb5caa65a0498c721ba04c4d0
Verdict: spec written

Amendment of SHARED-EQUAL-006 on the skeptic's findings (02-skeptic.md, commit 4fb0619), as 00-lead.md decisions 3–5 accept them.

## Changed requirements

- SHARED-EQUAL-001 — A struct without its own equality members — clarified: the coverage sentence now leaves out "a nullable value type, a value tuple, and a record struct, which SHARED-EQUAL-006 decides" (decision 3). No normative change.
- SHARED-EQUAL-006 — An anonymous type or a record is not looked through — changed (still a clarification of today's behavior):
  - decision 3: the normative sentence names "a generic record struct constructed with such a type argument"; the RH1001 example gains `record struct GenericKey<T>(T Inner)` and `HashSet<GenericKey<S>> f;` (not reported);
  - decision 4: the Why's contrast now says `Nullable<T>` and the value tuples are structs with equality members of their own that SHARED-EQUAL-001 would otherwise accept, named as exceptions by SHARED-EQUAL-003, and that the exception does not reach a class such as `System.Tuple<T1, T2>`; the RH1001 example gains `using System;` and `HashSet<Tuple<int, S>> g;` (not reported);
  - decision 5: the contrast sentence is now a reference, with no second MUST: "A value tuple or a nullable value type that holds such a struct other than through an anonymous type or a record, at any level of nesting, still lacks equality members as SHARED-EQUAL-003 states, …".
- RH1001 / RH1002 specs, rule pages, ledger — unchanged by this amendment.

## Examples for the tests

- SHARED-EQUAL-006, Example — RH1001: `KeyStruct`, `KeyClass`, `Dictionary<KeyStruct, int>`, `KeyStruct?`, `(int, KeyClass)`, `GenericKey<S>`, `Tuple<int, S>` not reported; `(int, S)` reported (the contrast is already pinned by SHARED-EQUAL-003 tests, per 02-skeptic.md row 6).
- SHARED-EQUAL-006, Example — RH1002: unchanged from 01-spec-author.md. Per decision 6, anonymous types are tested in RH1002 only.

## Examples checked

- Both SHARED-EQUAL-006 examples were extracted from the spec, with the markup removed. `scripts/compile-fixture.sh /tmp/eqfx`: 2 compiled, 0 with errors.
- Disposable harness (Roslyn `CompilationWithAnalyzers` over the Debug `Reihitsu.Analyzer.dll`; `src/` is unchanged since it was built): RH1001 example has exactly one RH1001, on `(int, S)` at line 23; RH1002 example has exactly one RH1002, on `GroupBy` at line 23. Both match the markup. `apply-fix.sh` is not usable because neither rule has a code-fix provider.
- `scripts/test.sh --project architecture`: 281 passed and 1 failed. The failure is the expected missing coverage of SHARED-EQUAL-006, which the test implementer closes.

## Output questions

_None._

## Internal choices

- The `Tuple<int, S>` line goes in the RH1001 example and not in the RH1002 example: one place is enough for the Why's edge case. Alternative: also `GroupBy(x => Tuple.Create(x.Value, x))` in RH1002.
- In the RH1001 example, fields are renamed so the contrast stays last (`f`, `g`, `h`).

## Follow-up candidates

_None._
