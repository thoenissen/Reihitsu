Role: spec author
Commit: ce84952
Verdict: change doc written

Repair round on decisions 5 and 6 of `00-lead.md`. The prompt carried the intended correction (follow SHARED-BODY-003), which is the lead's recorded decision 5; I checked it against the requirement text and found it holds.

## Changed requirements

_None._ No requirement changed. Change doc `sdd/changes/2026-12/keyword-spacing-where-checked.md`, *Code fixes*, corrected:
- The opening sentence no longer says that every fix formatting a node holding a pair writes the space. It now says that a fix that formats through the formatter writes the space in the part it formats, and that a part kept as written keeps its gap.
- The RH3205 and RH3206 bullets are replaced by one bullet. These fixes keep everything in front of `=>` as written (SHARED-BODY-003, `sdd/specs/shared/expression-body-conversion.md`), so `operator checked+(C a, C b)` and `operator checked(int, int)(C c)` keep their heads before and after the change. Formatting the document spaces them (FMT-SPACE-032).
- The sentence "Every other fix that formats a member or a type … the blank-line fixes and the expression-body fixes among them — writes the space in the same way" is removed. It was false for the expression-body fixes, and I did not verify it for the blank-line fixes.
- RH5110 is unchanged. Its test passes per `06-implementer.md`.
- Nothing else in the change doc or in FMT-SPACE-031/032 relied on the claim. I searched both for "fix", RH32xx, and RH51xx.

Code owners (commit 4507c81): I checked the implementer's edits and keep them as written. `VerbatimIdentifierKeywordSpacingRule` and `CheckedOperatorSpacingRule` exist under `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/`. They are listed after `QueryKeywordSpacingRule`, in the order of `SpacingPolicy._rules`. The `Code owners` row of `sdd/specs/formatter/horizontal-spacing.md` and the FMT-SPACE row of `sdd/specs/README.md` are identical. `06-implementer.md` reports that `EveryCodeOwnerNamesAnExistingType` passes.

## Examples for the tests

The two RH3205/RH3206 tests are now based on the corrected bullet. They expect the head as written (`checked+`, `checked(int, int)`) with a block body.

## Examples checked

- RH3205/RH3206 bullet: per the prompt, I ran no build, test, or `apply-fix.sh`. The outputs it states are those `06-implementer.md` observed from the current fixes: the block body, with the head kept as written.
- I did not run the architecture tests. This edit adds or removes no requirement-ID reference, `Uses` row, or code owner. The lead runs them.

## Output questions

_None._ An unchanged requirement (SHARED-BODY-003) decides the fix output.

## Internal choices

- I removed the claim about the blank-line fixes instead of keeping it unverified. The alternative was to verify each blank-line fix, which is outside this repair.

## Follow-up candidates

_None._
