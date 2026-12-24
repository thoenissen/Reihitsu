Role: spec author
Commit: 818bd5c8
Verdict: spec written

Carries out decision 18 of `00-lead.md`. Specs and change doc only; no code, test, or rule page changed.

## Changed requirements

- SHARED-ATTR-030 — The split fix is withheld on a line that begins inside an attribute list with several attributes — added.
- SHARED-ATTR-017 — pointer to SHARED-ATTR-030 in its exceptions — clarified.
- RH5502-004, RH5504-004, RH5506-004, RH5508-004, RH5510-004, RH5512-004, RH5514-005, RH5516-004, RH5518-004, RH5520-004, RH5522-004, RH5526-004, RH5528-004, RH5531-006 — title, reference, and `Why:` name SHARED-ATTR-030 — clarified.
- Change doc: header, What, Why, visible output change 7, one decision, two alternatives. The decision names `sdd/policy.md` as its basis, not a maintainer answer; the status stays `Accepted`.

## Examples for the tests

SHARED-ATTR-030 (four examples). Existing tests of the class in `tests/Reihitsu.Analyzer.Test/Formatting/` whose expected Fix All result or offered fix contradicts the new requirement:

- RH5506 `VerifyFixAllSplitsAListBehindASplitListOverSeveralLinesOfTheTypeInFrontOfIt`, RH5514 `…OfTheMethodInFrontOfIt`, RH5531 `…OfTheSameAccessor`.
- RH5514 `VerifyFixAllSplitsAListThatStartsOnALineBegunInsideAnotherList`: every row but `FirstListWithOneAttribute`.
- RH5514 `VerifyFixAllSplitsAListWhoseLineBeginsInsideAListTheFixIsWithheldFor`.

RH5514 `VerifyFixAllSplitsAListWhoseLineBeginsBehindASplitListOverSeveralLines` stays right: that line begins behind the `]`.

## Examples checked

Every input and output compiles (`scripts/compile-fixture.sh`: 7 fixtures, 0 with errors), with the attribute classes added.

- SHARED-ATTR-030, first example: `scripts/apply-fix.sh RH5514`, LF and CRLF. The code still offers both fixes and ends in the example's third block, as does the second block given as an input. That `[D, E]` gets no fix at first is not built yet.
- SHARED-ATTR-030, withheld cases: not built yet; today each `[D, E]` is split with the continuation's whitespace, and `[A, // c B]` gets no fix.
- SHARED-ATTR-030, offered cases: match the example, LF and CRLF.
- Change doc, section 7, both `before` results: a throwaway test in a worktree of `origin/main` (487bdf74) passed with them, LF.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because no test covers SHARED-ATTR-030 yet.

## Output questions

_None._ Withholding a fix for a rare input class is decided by `sdd/policy.md`, *Code-fix coverage*.

## Internal choices

- Every list with more than one attribute counts: also when the line begins inside its last attribute, when its own fix is withheld, and when another rule checks it, such as a parameter's merged list. This is decision 18 taken literally. Alternative: withhold only where a split of the same rule removes the line; it keeps the fix in these cases and needs further conditions. Consequence: behind a parameter's list or a list with a comment, the fix stays withheld until the other list is changed by hand, by another rule's fix, or by the formatter.
- The rule pages stay as they are: a withheld fix in a corner case.

## Follow-up candidates

_None._
