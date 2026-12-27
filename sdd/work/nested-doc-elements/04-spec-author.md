Role: spec author
Commit: 9464162
Verdict: change doc written

An amendment of the draft `ca42aac`; `02-spec-author.md` still holds for everything not named here.

- `sdd/changes/2026-12/nested-documentation-elements.md`: `Status: Accepted`. The code fix's title is `Normalize nested XML documentation element text layout` (section 7, a new decision, and a rejected alternative). Section 7 also shows an input on which RH8307 and RH8310 are both offered.
- No spec, rule page, or README row names the fix title, so none changed for it. The title's resource entry is new and stays the implementer's; the RH8307 entry stays as it is.

## Changed requirements

- RH8310-001 — A nested element whose content starts beside the start tag and ends below it is reported — clarified: the elements are judged as the parser reads them
- Non-goals of RH8301 and RH8309 — RH8310 added

## Examples for the tests

As in `02-spec-author.md`; no spec example changed. The malformed inputs behind the new wording of RH8310-001 are in `03-skeptic.md`, *Malformed XML*: a stray end tag at the top level in front of the elements (not reported) and behind them (reported).

## Examples checked

- Change doc, section 7, new block: `scripts/compile-fixture.sh` — compiled, 0 errors; `scripts/apply-fix.sh --diagnostics-only RH8307` — the RH8307 span matches in LF and CRLF. The RH8310 span was not run, because the rule does not exist in the tree; it is the shape of `B` in section 1, which `02-spec-author.md` ran on the prototype.
- `scripts/test.sh --project architecture`: 365 passed, 3 failed — `AnalyzerSpecHeaderMatchesItsRule`, `EveryCodeOwnerNamesAnExistingType`, and `EveryRequirementOfAnEnforcedSpecIsCovered`, the three expected until the rule and its tests exist.

## Output questions

_None._

## Internal choices

- RH8310-001 got the wording only. The alternative, a spec example with a stray end tag, was not added, because decision 4 asks for wording.
- SHARED-FIX-015 stays out of RH8310-005, as decision 4 states.

## Follow-up candidates

_None._
