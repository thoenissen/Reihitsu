Role: spec author
Commit: e7203f3
Verdict: spec written

Follow-up after the maintainer's batch-1 answers (1A, 2A, "as recommended"). The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside; it relayed the lead's recorded answers and decisions, which I worked from in `00-lead.md`.

Change doc `sdd/changes/2026-11/rh2001-auto-property-only.md`: `Status: Accepted` (lead's decision 5). Title, *What*, *Why*, and the affected-requirements row now name the partial exemption. *Visible output changes* gained 3 (`(field)`, `field!`, `@value`: reported before, not after) and 4 (a `partial` property: reported before, not after); the unchanged case and the rule page are now 5 and 6. *Decisions* gained "Only the exact forms add no logic" (1A) and "A `partial` property is never reported" (2A); *Alternatives considered* gained the two rejected readings. The #1251 Q4 answer reads "replaced by a field without losing logic" in *Why* and *Decisions* (lead decision 4).

Rule page `documentation/rules/RH2001.md` (Description): the `field` sentence now says every accessor with a body must be written exactly as `get => field;` / `set => field = value;` or their block forms, and any other form keeps the property compliant (1A); a new paragraph exempts partial properties (2A), next to the existing explicit-interface exemption. Note: `create-rule-doc` keeps "an exception" off rule pages; I added the partial paragraph because the lead asked for it and the page already lists its exemptions. Dropping that one paragraph is the alternative if the lead prefers the guideline.

## Changed requirements

- RH2001-001 — A private auto-implemented property is reported — changed: the coverage sentence excludes a `partial` property and points to RH2001-002 for it.
- RH2001-002 — Other properties are not reported — changed: a `partial` property is not reported, whatever its parts write; Why and a new example block ("a `partial` property": Value trivial, Doubled with logic, not reported).
- RH2001-013 — A property whose accessors only read and write `field` is reported — changed: the "leaves unspecified" and "does not decide a `partial` property" sentences are gone; the MUST NOT paragraph states that only the listed forms count token for token, so `get => (field);`, `get => field!;`, and `set => field = @value;` keep a property from being reported; Why records the maintainer's wording and the exact-forms answer; new example block (Wrapped, Forgiven, Escaped, not reported).

No requirement ID, `Uses` row, or code owner was added or removed.

## Examples for the tests

- RH2001-002: the new "a `partial` property" block (both properties not reported). Also the skeptic's P3/P4/P5 cells (attribute on either part) stay not reported under 2A.
- RH2001-013: the new block "`field` or `value` in parentheses, behind `!`, or written `@value`" (three properties, not reported). All need C# 14.
- Earlier handover 01's examples still hold.

## Examples checked

- RH2001-013 new block, one property per file (Wrapped, Forgiven, Escaped) — `scripts/compile-fixture.sh`: 3 compiled; `scripts/apply-fix.sh RH2001`: `no-fix-offered` each, LF and CRLF — reported today, matching change-doc entry 3 "before"; "after" not built.
- RH2001-002 partial block, and change-doc entry 4 alone — compile; `no-fix-offered` each — reported today, matching the "before"; "after" not built. `apply-fix.sh` does not print the location, so entry 4's "before" says "reported once" without marking the part.
- `scripts/test.sh --project architecture`: 280 passed, 1 failed — `RequirementCoverageTests`: RH2001-013 and RH2001-014 have no covering test yet (expected, unchanged from 01). `RuleDocumentationConventionTests` passes.

## Output questions

_None._

## Internal choices

- The partial exemption goes into RH2001-002 (the "not reported" list) rather than a new requirement. Alternative: a new RH2001-015. RH2001-002 already holds every other exemption, so the test implementer tags the partial tests `RH2001-002`.
- RH2001-002's attribute sentence stays singular ("its declaration"): under 2A a partial property is exempt before attributes are consulted, so the skeptic's "any of its declarations" wording is not needed.
- Skeptic's L16 (directives in an accessor body): kept on SHARED-DIAG-008 as in 01; nothing new written. The test implementer pins both symbol sets, as the skeptic recommends.

## Follow-up candidates

_None._
