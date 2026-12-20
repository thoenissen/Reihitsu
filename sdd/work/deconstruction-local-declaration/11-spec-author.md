Role: spec author
Commit: bf96d3d
Verdict: spec written

Repair round 1, for the two findings of `10-spec-checker.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore; it pointed at the finding's suggested change as a suggestion only.

## Changed requirements
- FMT-BLANK-002 — Local declarations are separated from other statements — clarified: the restated definition (the deconstruction forms and `(a, f) = t;`) is replaced by "Which statements are local declarations is SHARED-BLANK-009."
- RH5029-001 — A local declaration that follows another kind of statement needs a blank line — clarified: the inserted list of declaration kinds is replaced by the reference `(SHARED-BLANK-009)`.
- RH5021-001 — An expression statement that follows a local declaration needs a blank line — clarified: the list of declaration kinds is replaced by `(SHARED-BLANK-009)`; "MUST NOT report a deconstruction declaration, which is a local declaration itself" now reads "MUST NOT report an expression statement that is a local declaration", so the rule is stated by its cause and not by the shape.
- RH5021-002 — An assignment after a local declaration is exempt — clarified: the sentence repeating the RH5021-001 consequence for a deconstruction declaration after a declaration is removed; the spec's own part (an assignment that is not a local declaration, the deconstructing assignment included, is exempt) stays.
- Change doc `sdd/changes/2026-12/deconstruction-local-declaration.md`: `Affected requirements` gains `FMT-BREAK-056 (example)` and `FMT-SPACE-024 (example)` (checked: the diff's changed example lines sit under those two headings).

No requirement was added or retired; no example, ID, `Uses` row, or code owner changed. The one-line summaries under the RH5021 and RH5029 headers ("— a deconstruction declaration included —") were not named by the finding and are left as they are.

## Examples for the tests
None changed; the existing tags stay.

## Examples checked
No example changed, so none was re-run. `scripts/test.sh --project architecture`: Passed, 331 of 331.

## Output questions
_None._

## Internal choices
- RH5021-001's negative clause now names the cause ("an expression statement that is a local declaration") instead of dropping it; the alternative, dropping the clause because the first sentence already excludes it, would leave the negative side without its own statement (FC-002).

## Follow-up candidates
_None._
