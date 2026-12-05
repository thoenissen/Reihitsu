Role: spec author
Commit: 2fae4c39a89ce86a7a0fbdd3c9b150bc231fe364
Verdict: spec written

The prompt named no intended fix or hoped-for verdict beyond the lead's recorded decisions; the issue's own option A and the triage comment were read as proposals (agent text) and checked against the code and SHARED-EQUAL-001.

## Changed requirements

- SHARED-EQUAL-006 — An anonymous type or a record is not looked through — added (clarification of existing behavior; no change doc, per 00-lead.md decision 1). Ledger line inserted after SHARED-EQUAL-005 in `sdd/specs/requirement-ids.txt`.
- SHARED-EQUAL-001, SHARED-EQUAL-003 — unchanged. SHARED-EQUAL-001 already decides each case (classes and record structs MUST NOT lack equality members); SHARED-EQUAL-006 states that holding a struct without equality members does not change that, with the tuple contrast as the other side of the qualifier (FC-002).
- RH1001 / RH1002 specs — unchanged: their normative sentences say "lacks equality members as SHARED-EQUAL-001 and SHARED-EQUAL-003 define it", which SHARED-EQUAL-006 only narrows explicitly; their text does not reference SHARED-EQUAL-006, so their `Uses` rows stay as they are. Rule pages unchanged (nothing reported changes).

## Examples for the tests

- SHARED-EQUAL-006, Example — RH1001: record struct and record class keys holding `S` (`HashSet`, `Dictionary` key), `KeyStruct?`, `(int, KeyClass)` not reported; `(int, S)` reported as the contrast.
- SHARED-EQUAL-006, Example — RH1002: `GroupBy` with an anonymous-type key, a record struct key, a record class key; `Select(x => new { x }).Distinct()`; a tuple holding an anonymous type; a query `join` on anonymous types — none reported; `GroupBy(x => (x.Value, x))` reported as the contrast.
- Tests tag `[Requirement("SHARED-EQUAL-006")]`. `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered` fails until they exist (expected: it is the only failure of `scripts/test.sh --project architecture`, 281 others pass).

## Examples checked

- SHARED-EQUAL-006 RH1001 example: `scripts/compile-fixture.sh` — compiles. RH1001 has no code-fix provider, so `scripts/apply-fix.sh` cannot run it ("no code fix provider declares"); the diagnostics were checked with a disposable harness outside the repository (Roslyn `CompilationWithAnalyzers` over the Debug `Reihitsu.Analyzer.dll` built from this commit): exactly one RH1001, on `(int, S)` — matches the markup.
- SHARED-EQUAL-006 RH1002 example: `scripts/compile-fixture.sh` — compiles; same harness: exactly one RH1002, on the `GroupBy` of `(x.Value, x)` — matches the markup.

## Output questions

_None._ The unchanged SHARED-EQUAL-001 decides every case of the issue; today's output agrees with it.

## Internal choices

- A new requirement SHARED-EQUAL-006 rather than a sentence added to SHARED-EQUAL-001 or SHARED-EQUAL-003: the reason for not looking through these types differs from SHARED-EQUAL-001's Why (they do reach the inner struct's `ValueType` members), so it is its own decision with its own Why. Alternative: extend SHARED-EQUAL-003 with a closing sentence.
- The Why does not claim that `Nullable<T>` and value tuples are the only types ever looked through: SHARED-EQUAL-001 leaves a generic struct with its own equality members holding such a struct unspecified, and SHARED-EQUAL-006 keeps it so.
- RH1001/RH1002 specs left untouched (see above). Alternative: name SHARED-EQUAL-006 in their normative sentences and `Uses` rows.

## Follow-up candidates

_None._
