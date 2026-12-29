Role: spec checker
Commit: cfc3a8a
Verdict: findings

After repair round 1 (`git diff 1790de6..HEAD`, and the run's whole diff). The four findings of `07-spec-checker.md` are resolved. One new low finding, wording only, in text the repair added: no production code, test, or output changes for it. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2252

### Findings

_None._

Finding 4 of 07 is resolved: RH5114-001's MUST NOT names the opening brace of a namespace.

## thoenissen/Reihitsu#2251

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 (low) | 2 | `sdd/specs/shared/attribute-targets.md`, SHARED-ATTR-008, third paragraph against the second and the first | The second paragraph says "This requirement covers a list outside every initializer and anonymous object", while the new third one decides "one inside an initializer or anonymous object included": the coverage sentence excludes what the requirement now states. The third paragraph's subject, "The fix of any list that SHARED-ATTR-004 reports", also does not say "of a rule that requires the list on its own line", and SHARED-ATTR-004 reports lists of same-line rules too (RH5523), whose fix the code does not withhold at skipped text; only the heading and the first paragraph limit it. Limit the coverage sentence to the indentation, and name the separate-line fix in the third paragraph. | spec author |

Findings of 07:

- 1 resolved: SHARED-ATTR-008 is scoped to a list SHARED-ATTR-004 reports, and the change doc lists it as changed.
- 2 resolved: SHARED-ATTR-032 states the withheld fix for anything but whitespace in the gap in front, skipped text included, as `TryGetFixableAttributeList` does; `SkippedTextInFrontOfTheListWithholdsTheFix` covers it.
- 3 resolved: SHARED-ATTR-032 names a comment that SHARED-FIX-017 counts, with the documentation comment as the example, which an existing test covers.

## Whole run

No finding of its own.

The repair, checked in full: SHARED-ATTR-008's withholding matches the code (`isBehind` and `HoldsOnlyWhitespace` on the gap behind, for every separate-line rule of the base, also inside an initializer; a gap the fix leaves as written is not looked at); its `Why:` matches `WouldJoinAcrossUnjoinableTrivia`, which counts comments, directives, and disabled text. The rule specs' fix requirements refer to SHARED-ATTR-008, and none of RH5501, RH5503, or RH5511 (sampled) claims that its listed reasons are the only ones. The change doc's `What`, `Why`, visible output change 6, decision, and alternative agree with the requirement and the tests; the output before matches `00-lead.md`, *Verified on `main`*.

## Checked

1. Change doc: ok. Still `Accepted`; SHARED-ATTR-008 is listed as changed; visible output change 6 is a withheld fix for a rare class, recorded under `Decisions` as taken without the maintainer.
2. Specs match the diff: finding 1 (#2251).
3. IDs: ok. The repair adds, removes, and renames none.
4. Code owners: ok. The repair adds, removes, and renames none.
5. User documentation: ok. The repair changes no rule page; a withheld fix for skipped text needs no page note.
6. Open questions: ok. Neither 01 nor 02 changed; the repair's handovers raise no output question; the skipped-text candidate of 08 was taken into the repair (decision 13), and 09 to 12 list no new candidate.
7. Coverage: ok. No file outside `sdd/work/` changed since `3bf9339`, so the architecture run of `12-cleaner.md` stands and was not repeated: `scripts/test.sh --project architecture`, 368 passed, 0 failed. No new requirement.
8. Tags: ok. `SkippedTextBehindTheListWithholdsTheFix` carries SHARED-ATTR-008 (added by the implementer, decision 14, recorded in 10 rather than in the test implementer's table); the other new tests carry what the table of 09 names.
9. Nothing left behind: ok. Only `sdd/work/header-line-sharing/`.
